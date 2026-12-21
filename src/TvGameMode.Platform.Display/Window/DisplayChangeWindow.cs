using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;

namespace TvGameMode.Platform.Display.Window;

internal sealed unsafe class DisplayChangeWindow : IDisposable
{
    private const string ClassName = "TvGameModeDisplayChangeWindow";
    private const string ThreadName = "display-change-listener";
    private static readonly TimeSpan ShutdownTimeout = TimeSpan.FromSeconds(2);

    private readonly Action _onDisplayChanged;
    private readonly WNDPROC _windowProcedure;
    private readonly ManualResetEventSlim _started = new();
    private readonly Thread _thread;
    private HWND _window;

    public DisplayChangeWindow(Action onDisplayChanged)
    {
        _onDisplayChanged = onDisplayChanged;
        _windowProcedure = HandleMessage;
        _thread = new Thread(RunMessageLoop) { IsBackground = true, Name = ThreadName };
        _thread.Start();
        _started.Wait();
    }

    public void Dispose()
    {
        if (_window != HWND.Null)
            PInvoke.PostMessage(_window, PInvoke.WM_CLOSE, default, default);

        _thread.Join(ShutdownTimeout);
        _started.Dispose();
    }

    private void RunMessageLoop()
    {
        _window = CreateWindow();
        _started.Set();
        while (_window != HWND.Null && PInvoke.GetMessage(out var message, HWND.Null, 0, 0) > 0)
        {
            PInvoke.TranslateMessage(message);
            PInvoke.DispatchMessage(message);
        }

        PInvoke.UnregisterClass(ClassName, null);
    }

    private HWND CreateWindow()
    {
        fixed (char* className = ClassName)
        {
            var windowClass = new WNDCLASSEXW
            {
                cbSize = (uint)Marshal.SizeOf<WNDCLASSEXW>(),
                lpfnWndProc = _windowProcedure,
                lpszClassName = className,
            };
            PInvoke.RegisterClassEx(windowClass);
            return PInvoke.CreateWindowEx(0, ClassName, ClassName, 0, 0, 0, 0, 0, HWND.Null, null, null, null);
        }
    }

    private LRESULT HandleMessage(HWND window, uint message, WPARAM wParam, LPARAM lParam)
    {
        switch (message)
        {
            case PInvoke.WM_DISPLAYCHANGE:
                _onDisplayChanged();
                break;
            case PInvoke.WM_CLOSE:
                PInvoke.DestroyWindow(window);
                return default;
            case PInvoke.WM_DESTROY:
                PInvoke.PostQuitMessage(0);
                return default;
        }

        return PInvoke.DefWindowProc(window, message, wParam, lParam);
    }
}
