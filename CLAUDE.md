# CLAUDE.md — TV Game Mode

Утилита для Windows: по комбинации кнопок геймпада переключает ПК между режимами **ПК** и **ТВ** (дисплеи, звук, Steam Big Picture, управление Smart TV по сети).

## Источники истины

| Документ | Назначение |
| :--- | :--- |
| `docs/tv_game_mode.md` | Техническое задание. Единственный источник требований. |
| `docs/tv_game_mode.html` | Интерактивный макет UI: внешний вид и поведение. Логику из его JS не переносить: это имитация. |
| `docs/ROADMAP.md` | Порядок работ. Агент берёт задачи только оттуда. |

Если код и ТЗ расходятся, прав ТЗ. Если ТЗ неоднозначно, не угадывай: запиши вопрос в раздел «Открытые вопросы» в `docs/ROADMAP.md` и остановись на этой задаче.

---

## Стек

C# 14 · .NET 10 LTS · WPF · CommunityToolkit.Mvvm · Microsoft.Extensions.Hosting (DI, конфигурация, логирование) · SDL3 (`ppy.SDL3-CS`) · NAudio.Wasapi · CsWin32 · H.NotifyIcon.Wpf · Serilog · xUnit + Shouldly + NSubstitute · Inno Setup.

Новые NuGet-пакеты добавляются только после того, как проверены лицензия (MIT/Apache/BSD) и активность поддержки. Каждое добавление обосновывается в описании коммита.

## Структура решения

```
TvGameMode.sln
Directory.Build.props          общие настройки, анализаторы, TreatWarningsAsErrors
Directory.Packages.props       центральное управление версиями пакетов
.editorconfig
src/
  TvGameMode.Core/                 net10.0 — домен, pipeline, правила, интерфейсы портов. Без Windows API.
  TvGameMode.App/                  net10.0-windows — WPF, ViewModels, трей, DI-композиция
  TvGameMode.Platform.Display/     CCD API
  TvGameMode.Platform.Audio/       Core Audio + IPolicyConfig
  TvGameMode.Platform.Gamepad/     SDL3
  TvGameMode.Platform.Steam/       процесс, реестр, URI
  TvGameMode.Platform.Shell/       автозапуск, единственный экземпляр, уведомления, DPAPI
  TvGameMode.Tv.Network/           WoL, проверка доступности, SSDP/mDNS, ARP
  TvGameMode.Tv.WebOs/
  TvGameMode.Tv.Tizen/
  TvGameMode.Tv.AndroidAdb/
tests/
  TvGameMode.Core.Tests/
  TvGameMode.Tv.Tests/
  TvGameMode.App.Tests/            ViewModels
tools/
  TvGameMode.Sandbox/              консольная утилита для ручной проверки адаптеров на реальном железе
```

**Направление зависимостей:** `App → Core ← Platform.* / Tv.*`. `Core` ни от кого не зависит. Адаптеры реализуют интерфейсы (порты) из `Core` и друг о друге не знают. Собирает всё вместе только `App` (composition root).

## Команды

```bash
dotnet build -c Release                     # 0 ошибок, 0 предупреждений
dotnet test                                 # все тесты зелёные
dotnet format --verify-no-changes           # форматирование соответствует .editorconfig
dotnet run --project tools/TvGameMode.Sandbox -- display list   # ручная проверка адаптера
```

---

## Как писать код

### Главное правило: код без комментариев

Код объясняет себя сам: через имена, маленькие методы и типы. **Комментарии запрещены**, включая XML-doc, `// TODO`, закомментированный код и `#region`.

Если хочется написать комментарий, это сигнал к рефакторингу:

| Хочется написать | Сделай вместо этого |
| :--- | :--- |
| `// ждём, пока Windows поднимет HDMI-аудио` | `await WaitForAudioEndpointAsync(...)` |
| `// 9 — порт WoL` | `private const int WakeOnLanPort = 9;` |
| `// проверяем, что настроено` | `if (!settings.IsComplete)` |
| `// шаг 3: применяем дисплеи` | отдельный класс `ApplyDisplayStep` |
| `// TODO` | задача в `docs/ROADMAP.md` |

Почему именно так устроено (например, почему Big Picture закрывается до смены экранов), описано в ТЗ. В коде остаётся только **что** делается, выраженное именами.

### Принципы

* **SRP.** У класса одна причина для изменения. `SwitchPipeline` выстраивает шаги и не знает про CCD. `CcdDisplayConfigurator` применяет конфигурацию и не знает про профили.
* **OCP.** Новая платформа ТВ — это новые реализации `ITvInputSwitcher` / `ITvPower` / `ITvPairing` и регистрация в `ITvControllerFactory`. Существующие классы не меняются: никаких `switch (platform)` в бизнес-логике.
* **LSP.** Любая реализация порта взаимозаменяема и выполняет его контракт (таймауты, отмена, тип результата).
* **ISP.** Узкие интерфейсы: `ITvPower`, `ITvInputSwitcher`, `ITvPairing`, а не один `ITvEverything`.
* **DIP.** `Core` зависит только от абстракций. Конкретные классы создаются только в DI-контейнере `App`.
* **DRY.** Одно знание хранится в одном месте: значения по умолчанию в одном классе, тексты UI в `.resx`, а таймауты в `TimeoutPolicy`. Совпадение по форме ещё не дублирование: обобщай после третьего повтора.
* **KISS / YAGNI.** Не делай того, чего нет в ТЗ или задаче. Никаких «на будущее» фабрик, плагинов или настроек.
* **Закон Деметры.** Не используй цепочки вида `a.B.C.Do()`: попроси нужное у ближайшего объекта.
* **Композиция вместо наследования.** Наследование допускается только от фреймворковых базовых классов (`ObservableObject`, `Window`).
* **CQS.** Метод либо меняет состояние, либо возвращает данные.
* **Fail fast.** Проверки аргументов и защитные условия делаются в начале метода, затем следует основной путь без вложенности.

### Ограничения размера

| Метрика | Предел |
| :--- | :--- |
| Строк в методе | ≤ 20 |
| Строк в классе | ≤ 200 |
| Параметров метода | ≤ 3, иначе объект-параметр (`record`) |
| Вложенность блоков | ≤ 2 |
| Типов в файле | 1 (имя файла совпадает с именем типа) |

### Именование

* Имена полные и предметные: `displayDelay`, а не `dd`, `tmp` или `data`. Допустимые сокращения: `Id`, `Ip`, `Mac`, `Hdmi`, `Hdr`, `Adb`, `Ui`.
* Классы — существительные (`AudioEndpointWatcher`), методы — глаголы (`ApplyAsync`, `TryParse`). Булевы члены начинаются с `Is`/`Has`/`Can`/`Should`.
* Асинхронные методы оканчиваются на `Async`. Интерфейсы начинаются с `I`, приватные поля с `_camelCase`, константы пишутся в `PascalCase`.
* Имена доменных понятий совпадают с ТЗ: `Mode.Pc`/`Mode.Tv`, `Topology`, `Combo`, `HoldTime`, `DisplayDelay`, `BootWait`.
* Код и идентификаторы на английском. Тексты для пользователя на русском и только в `Resources/Strings.resx`.

### C#

* `<Nullable>enable</Nullable>`, `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`, `<AnalysisLevel>latest-recommended</AnalysisLevel>`.
* File-scoped namespaces, primary constructors, `required`/`init`-свойства, collection expressions `[...]`.
* Классы по умолчанию `sealed`. Модели и сообщения — `record` / `readonly record struct`. Состояние неизменяемо: изменения делаются через `with`.
* Pattern matching и `switch`-выражения вместо цепочек `if/else` по типу или enum.
* `var`, когда тип очевиден из правой части.
* Никакого изменяемого статического состояния и самописных singleton: время жизни объектов задаёт DI.
* Время и задержки берутся только через `TimeProvider` (в тестах `FakeTimeProvider`). `DateTime.Now`, `Thread.Sleep` и `Task.Delay` без провайдера запрещены.
* Асинхронность сквозная: `.Result`, `.Wait()` и `async void` запрещены (кроме обработчиков событий WPF). Каждый асинхронный метод принимает `CancellationToken` последним параметром. В библиотеках используется `ConfigureAwait(false)`.
* Ресурсы освобождаются через `using` / `await using`. Классы с нативными ресурсами реализуют `IDisposable`, хэндлы оборачиваются в `SafeHandle`.
* Магические числа и строки запрещены: используй именованные константы или `TimeoutPolicy` / `Defaults`.

### Ошибки

* Ожидаемые сбои (ТВ не ответил, нет аудиоустройства, отказ сопряжения) возвращаются как значения: `StepResult` / `Result<T>` с типизированной причиной. Исключения нужны только для программных ошибок и нарушения инвариантов.
* Пустые `catch` и `catch (Exception)` без повторного выброса запрещены. Исключение: граница pipeline-шага и глобальный обработчик в `App`, где ошибка логируется и превращается в `StepResult.Failed`.
* Логи структурные: `logger.LogWarning("Audio endpoint {EndpointName} not found after {Attempts} attempts", ...)`. Уровни соответствуют ТЗ: `INFO`, `OK` (Information с признаком успеха), `WARN`, `ERR`.
* **Секреты (client-key, токен, код ADB) никогда не попадают в лог.** Для них используется тип `Secret`, у которого `ToString()` возвращает `******`.

### MVVM и UI

* ViewModel не ссылается на типы WPF (`Window`, `Brush`, `Visibility`, `Dispatcher`), поэтому её можно тестировать в `net10.0`.
* В code-behind допустим только код представления (анимации, фокус). Логика живёт в ViewModel, команды делаются через `[RelayCommand]`.
* Каждый контрол из дизайн-кода (segmented control, dropdown, stepper, toggle, toast) — отдельный переиспользуемый `Control` со стилем в `Themes/`. Цвета и размеры задаются только ресурсами из `Themes/Tokens.xaml` и совпадают с §2 ТЗ.
* Черновик настроек — неизменяемая копия `AppSettings`. «Сохранить» валидирует и коммитит её, «Отмена» отбрасывает.

### Interop

* Сигнатуры P/Invoke генерируются CsWin32 (`NativeMethods.txt`). Ручной `[DllImport]` допустим только для того, чего нет в metadata (`IPolicyConfig`).
* Interop существует только внутри `Platform.*`. Наружу видны доменные типы, а не `DISPLAYCONFIG_PATH_INFO`.

### Пример стиля

```csharp
namespace TvGameMode.Core.Switching.Steps;

public sealed class SwitchAudioStep(IAudioService audio, TimeProvider time) : ISwitchStep
{
    private const int MaxAttempts = 3;
    private static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(1);

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var target = context.Profile.Audio;
        var endpoint = await WaitForEndpointAsync(target.EndpointId, cancellationToken);

        if (endpoint is null)
            return StepResult.Warning(StepFailure.AudioEndpointMissing(target.DisplayName));

        await audio.SetDefaultAsync(endpoint, context.AudioRoles, cancellationToken);
        return await ApplyVolumeAsync(endpoint, context.Profile.Volume, cancellationToken);
    }

    private async Task<AudioEndpoint?> WaitForEndpointAsync(AudioEndpointId id, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            if (audio.FindActive(id) is { } endpoint)
                return endpoint;

            await Task.Delay(RetryInterval, time, cancellationToken);
        }

        return null;
    }

    private async Task<StepResult> ApplyVolumeAsync(AudioEndpoint endpoint, VolumeSetting volume, CancellationToken cancellationToken) =>
        volume switch
        {
            VolumeSetting.Unchanged => StepResult.Success,
            VolumeSetting.Level level => await audio.SetVolumeAsync(endpoint, level, cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(volume)),
        };
}
```

---

## Тесты

* `Core` покрывается юнит-тестами на фейках портов. Каждая строка таблицы краевых случаев (§6 ТЗ) — хотя бы один тест.
* Имя теста — фраза о поведении: `Switching_to_tv_skips_hdmi_when_tv_does_not_respond`.
* Структура Arrange / Act / Assert разделяется пустыми строками, без комментариев.
* Один сценарий поведения на тест. Никаких `Thread.Sleep`: время управляется через `FakeTimeProvider`.
* Адаптеры к железу (`Platform.*`) юнит-тестами не покрываются. Их проверяют вручную через `tools/TvGameMode.Sandbox`, а сценарий проверки записывается в описание задачи в `docs/ROADMAP.md`.
* Протокольные клиенты ТВ (`Tv.*`) тестируются на записанных сообщениях (фейковый WebSocket/UDP), без реального ТВ.

## Как работает агент

1. Возьми **первую незакрытую задачу**, у которой закрыты все зависимости (`docs/ROADMAP.md`). Задачи с пометкой `∥` можно делать параллельно.
2. Прочитай разделы ТЗ, указанные в задаче, и соответствующий экран макета.
3. Для `Core` сначала пиши тесты, затем реализацию.
4. Перед завершением выполни `build`, `test` и `format --verify-no-changes`. Все три должны пройти чисто.
5. Отметь задачу `[x]` в `docs/ROADMAP.md`. Если появилась новая работа, добавь задачу в конец нужного этапа, а не делай её молча.
6. Один коммит на задачу в формате Conventional Commits: `feat(core): switch pipeline with critical display step`.
7. Не меняй ТЗ и макет без явного запроса пользователя.

## Definition of Done

* Требования задачи выполнены, критерии «Готово, когда» подтверждены.
* Сборка без предупреждений, тесты зелёные, форматирование чистое.
* Нет комментариев, магических чисел и закомментированного кода. Ограничения размера соблюдены.
* Тексты UI в `.resx`, секреты не логируются.
* Задача отмечена в `docs/ROADMAP.md`.
