namespace JayCo413.AvaloniaMdi
{
    /// <summary>
    /// How <see cref="MdiDesktop.Tile(MdiTileOrientation)"/> lays windows out.
    /// </summary>
    public enum MdiTileOrientation
    {
        /// <summary>Windows are stacked one above another (each spans the full width) as far as it fits, in a grid.</summary>
        Horizontal,

        /// <summary>Windows stand side by side (each spans the full height) as far as it fits, in a grid.</summary>
        Vertical,
    }
}
