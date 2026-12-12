namespace JayCo413.AvaloniaMdi
{
    /// <summary>
    /// The display state of an <see cref="MdiWindow"/> on its <see cref="MdiDesktop"/>.
    /// </summary>
    public enum MdiWindowState
    {
        /// <summary>The window uses its own position and size.</summary>
        Normal,

        /// <summary>Only the title bar is shown, parked along the bottom of the desktop.</summary>
        Minimized,

        /// <summary>The window fills the whole desktop.</summary>
        Maximized,
    }
}
