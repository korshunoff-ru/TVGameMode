<div align="center">

**[English](README.md)** · Русский

# TV Game Mode

**Одна комбинация кнопок на геймпаде, и ПК превращается в игровую консоль на телевизоре. Ещё одна, и всё возвращается обратно.**

[![CI](https://github.com/korshunoff-ru/TVGameMode/actions/workflows/ci.yml/badge.svg)](https://github.com/korshunoff-ru/TVGameMode/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10_LTS-512BD4)
![Windows 10 | 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4)
![WPF](https://img.shields.io/badge/UI-WPF-1A9FFF)
![Release](https://img.shields.io/github/v/release/korshunoff-ru/TVGameMode?include_prereleases)
![Downloads](https://img.shields.io/github/downloads/korshunoff-ru/TVGameMode/total)
![License: MIT](https://img.shields.io/github/license/korshunoff-ru/TVGameMode)

</div>

---

Утилита для Windows. Сидит в трее, слушает геймпад даже когда фокус у игры и по комбинации кнопок переключает ПК между двумя режимами:

| | Режим ПК | Режим ТВ |
| :--- | :--- | :--- |
| **Экран** | монитор | телевизор: разрешение, частота, HDR |
| **Звук** | наушники или колонки | HDMI-аудио телевизора, громкость по желанию |
| **Steam** | Big Picture закрывается | открывается Big Picture на ТВ |
| **Телевизор** | выключается (по желанию) | включается и переключается на нужный HDMI |

Права администратора не нужны.

> **Языки:** интерфейс на английском и русском. По умолчанию берётся язык Windows, переключатель находится в шапке окна. Новый язык добавляется ещё одним файлом `Strings.<культура>.resx`, без правок кода.

<div align="center">

![Главный экран: профили ПК и ТВ и комбинация переключения](docs/images/ru/dashboard.png)

*Главный экран: два профиля и одна комбинация кнопок.*

![Настройки: экраны и звук](docs/images/ru/settings-screens-audio.png)

*Настройки → «Экраны и звук».*

</div>

## Два способа играть на ТВ

Выбирается на вкладке **«Умный ТВ»**.

| | Картинка по HDMI (по умолчанию) | Steam Link |
| :--- | :--- | :--- |
| **Телевизор** | монитор компьютера, подключён кабелем | Android TV с приложением Steam Link в той же сети |
| **Экраны и звук ПК** | переключаются на ТВ | не меняются |
| **Что настроить** | дисплеи, аудиоустройства, комбинацию кнопок | адрес ТВ, сопряжение по ADB, комбинацию кнопок |

Со **Steam Link** комбинация будит телевизор, запускает Steam, открывает на ТВ приложение Steam Link и подключается. Приложение проверяет, что трансляция действительно началась, а при возврате на ПК останавливает её, закрывает Steam Link и возвращает на телевизор то, что было до этого. Если завершить трансляцию на самом ТВ, через 10 секунд приложение само перейдёт в режим ПК. По желанию монитор ПК гаснет на время игры.

Перед первым переключением установите [Steam Link](https://play.google.com/store/apps/details?id=com.valvesoftware.steamlink) на телевизор и один раз подключите его к компьютеру.

## Возможности

- **Переключение по комбинации кнопок.** От 2 до 4 кнопок, время удержания настраивается. Работает в фоне через SDL3: Xbox (включая Guide), DualSense, DualShock 4, Switch Pro и обычные HID-геймпады.
- **Дисплеи.** Топология (только монитор, только ТВ, расширить, дублировать), разрешение, частота, основной дисплей и HDR применяются одним вызовом CCD API. Если применить не удалось, конфигурация восстанавливается из снимка.
- **Звук.** Устройство по умолчанию меняется вместе с экраном. Программа ждёт, пока Windows поднимет HDMI-аудио телевизора.
- **Steam Big Picture.** Запускается на ТВ и закрывается при возврате на ПК, до смены экранов, чтобы окно не осталось на выключенном телевизоре.
- **Steam Link** (по желанию): игра на ТВ по сети, без кабеля и без переключения экранов ПК.
- **Управление Smart TV по сети** (необязательно): включение (Wake-on-LAN или ADB), выбор HDMI-входа, выключение. Сопряжение с телевизором из интерфейса.
- **Трей и автозапуск.** Меню режимов, анимация переключения, запуск свёрнутым.
- **Уведомления, журнал, поиск ТВ в сети.** Структурный лог с вкладкой в настройках, поиск телевизора по SSDP/mDNS/ARP и автоматическое обновление IP, если роутер выдал новый.

## Поддерживаемые телевизоры

Управление Smart TV — только **Android TV / Google TV**: ADB по сети (`dumpsys tv_input` и intent для открытия HDMI-входа). Проверено на Xiaomi Mi TV.

Для Android TV список HDMI-входов берётся у самого телевизора, а вход, открытый сейчас, помечается в настройках зелёной точкой. `adb.exe` в дистрибутив не входит (лицензия Android SDK): программа предложит скачать Platform-Tools с `dl.google.com` или принять путь к вашему.

## Установка

**[Скачайте последнюю portable-сборку в разделе Releases](https://github.com/korshunoff-ru/TVGameMode/releases/latest)**, распакуйте архив и запустите `TvGameMode.App.exe`. Установка и .NET не нужны. Сборка не подписана кодом, поэтому при первом запуске SmartScreen может предупредить: нажмите **Подробнее** → **Выполнить в любом случае**. Файл `.sha256` рядом с архивом позволяет проверить загрузку.

Пакеты можно собрать и самому:

```powershell
build\publish-portable.ps1        # portable: self-contained single-file ZIP в artifacts\
build\build-installer.ps1         # установщик Inno Setup 6 (нужен установленный Inno Setup)
```

Установщик ставит программу framework-dependent и при необходимости докачивает .NET 10 Desktop Runtime.

Требования: Windows 10 22H2 или Windows 11, x64.

## Быстрый старт

1. Запустите программу и на вкладке **«Экраны и звук»** выберите дисплей ПК и дисплей ТВ, аудиоустройство для каждого профиля.
2. На главном экране запишите **комбинацию кнопок** (например `Back + Start`).
3. По желанию на вкладке **«Умный ТВ»** укажите IP или найдите телевизор в сети и пройдите сопряжение по ADB. Выберите, как играть: картинка по HDMI или Steam Link. Кнопки «Тест: включить ТВ» и «Тест: сменить HDMI» проверяют связь, не сохраняя настройки.
4. Нажмите «Сохранить». Когда заполнено всё обязательное, программа считается настроенной и комбинация работает.

Конфигурация лежит в `%APPDATA%\TVGameMode\config.json`. Токены и ключи сопряжения шифруются DPAPI и в логи не попадают.

## Сборка из исходников

Нужен [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) и Windows.

```powershell
dotnet build -c Release                     # 0 ошибок, 0 предупреждений
dotnet test                                 # все тесты зелёные
dotnet format --verify-no-changes           # форматирование по .editorconfig
```

Ручная проверка адаптеров на реальном железе, без запуска интерфейса:

```powershell
dotnet run --project tools/TvGameMode.Sandbox -- display list
```

## Устройство проекта

```
src/
  TvGameMode.Core/               домен, pipeline, правила, порты. Без Windows API
  TvGameMode.App/                WPF, ViewModels, трей, DI
  TvGameMode.Platform.Display/   CCD API
  TvGameMode.Platform.Audio/     Core Audio + IPolicyConfig
  TvGameMode.Platform.Gamepad/   SDL3
  TvGameMode.Platform.Steam/     процесс, реестр, steam://
  TvGameMode.Platform.Shell/     автозапуск, один экземпляр, уведомления, DPAPI
  TvGameMode.Tv.Network/         WoL, доступность, SSDP/mDNS, ARP
  TvGameMode.Tv.AndroidAdb/
tests/                           xUnit + Shouldly + NSubstitute
tools/TvGameMode.Sandbox/        консольная проверка адаптеров на железе
```

Зависимости идут в одну сторону: `App → Core ← Platform.* / Tv.*`. `Core` ничего не знает о Windows и о конкретных телевизорах, а адаптеры реализуют его интерфейсы и друг о друге не знают. Другую платформу ТВ можно добавить новыми реализациями портов, без правок существующего кода.

**Стек:** C# 14, .NET 10, WPF, CommunityToolkit.Mvvm, Microsoft.Extensions.Hosting, SDL3, NAudio.Wasapi, CsWin32, H.NotifyIcon.Wpf, Serilog.

## Документация

| Файл | Что внутри |
| :--- | :--- |
| [`docs/tv_game_mode.md`](docs/tv_game_mode.md) | техническое задание: единственный источник требований |
| [`docs/tv_game_mode.html`](docs/tv_game_mode.html) | интерактивный макет интерфейса |
| [`docs/ROADMAP.md`](docs/ROADMAP.md) | задачи, статус и открытые вопросы |
| [`docs/edge-cases.md`](docs/edge-cases.md) | краевые случаи и их обработка |
| [`CLAUDE.md`](CLAUDE.md) | правила кода и порядок работы над проектом |

## Лицензия

[MIT](LICENSE)

## Участие

Правила кода строгие: без комментариев, методы до 20 строк, классы до 200, `TreatWarningsAsErrors`. Они описаны в `CLAUDE.md`. Перед pull request выполните три команды из раздела «Сборка»: CI проверяет то же самое.
