namespace JayCo413.AvaloniaMdi
{
    /// <summary>
    /// Data for the <see cref="MdiDesktop"/> window events.
    /// </summary>
    /// <param name="window">The window the event is about; null when no window is active any more.</param>
    public sealed class MdiWindowEventArgs(MdiWindow? window) : EventArgs
    {
        /// <summary>Gets the window the event is about; null when no window is active any more.</summary>
        public MdiWindow? Window { get; } = window;
    }
}
