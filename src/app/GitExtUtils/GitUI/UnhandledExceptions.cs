using System.Runtime.ExceptionServices;

namespace GitUI;

/// <summary>
///  Reports exceptions that no caller handles, such as one of a task that runs in the
///  background, to the application, which shows them to the user. It takes the place of the
///  thread exception event of WinForms.
/// </summary>
public static class UnhandledExceptions
{
    /// <summary>
    ///  Occurs when <see cref="Report"/> reports an exception. The application handles it from
    ///  startup on, for example by offering to send a bug report.
    /// </summary>
    public static event ThreadExceptionEventHandler? Reported;

    /// <summary>
    ///  Reports <paramref name="exception"/> to the handlers of <see cref="Reported"/>. Without a
    ///  handler, it throws the exception again with its original stack trace, so that the
    ///  exception is not lost.
    /// </summary>
    public static void Report(Exception exception)
    {
        if (Reported is ThreadExceptionEventHandler handler)
        {
            handler(null!, new ThreadExceptionEventArgs(exception));
            return;
        }

        ExceptionDispatchInfo.Capture(exception).Throw();
    }
}
