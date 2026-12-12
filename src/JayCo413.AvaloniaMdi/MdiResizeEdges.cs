namespace JayCo413.AvaloniaMdi
{
    /// <summary>
    /// The edges of a window that move while it is resized. Corners combine two edges.
    /// </summary>
    [Flags]
    public enum MdiResizeEdges
    {
        /// <summary>No edge: the window does not resize.</summary>
        None = 0,

        /// <summary>The left edge.</summary>
        Left = 1,

        /// <summary>The top edge.</summary>
        Top = 2,

        /// <summary>The right edge.</summary>
        Right = 4,

        /// <summary>The bottom edge.</summary>
        Bottom = 8,
    }
}
