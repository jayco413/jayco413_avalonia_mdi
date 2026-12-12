using Avalonia;

namespace JayCo413.AvaloniaMdi
{
    /// <summary>
    /// The geometry behind the desktop: cascade and tile layouts, keeping windows reachable, resizing from an edge and
    /// parking minimized windows. Pure functions of their inputs, so they can be tested without a user interface.
    /// </summary>
    public static class MdiLayout
    {
        /// <summary>The default distance between cascaded windows, in device-independent pixels.</summary>
        public const double DefaultCascadeStep = 26;

        /// <summary>
        /// Returns the bounds of the window at <paramref name="index"/> in a cascade: each window is offset down and to
        /// the right of the previous one; the cascade starts again at the top left when it would leave the desktop.
        /// </summary>
        /// <param name="index">Zero-based position in the cascade.</param>
        /// <param name="desktop">The desktop size.</param>
        /// <param name="size">The size the window wants; it is shrunk to fit the desktop.</param>
        /// <param name="step">The offset between windows.</param>
        public static Rect Cascade(int index, Size desktop, Size size, double step = DefaultCascadeStep)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            double width = Math.Max(1, Math.Min(size.Width, desktop.Width));
            double height = Math.Max(1, Math.Min(size.Height, desktop.Height));
            int perRun = Math.Max(1, (int)Math.Floor(Math.Min(desktop.Width - width, desktop.Height - height) / step) + 1);
            int position = index % perRun;
            return new Rect(position * step, position * step, width, height);
        }

        /// <summary>
        /// Splits the desktop into <paramref name="count"/> tiles, in reading order. Windows are arranged in a grid with
        /// as many columns (vertical) or rows (horizontal) as needed; the last row or column takes any remaining space.
        /// </summary>
        /// <param name="count">The number of windows.</param>
        /// <param name="desktop">The desktop size.</param>
        /// <param name="orientation">Side by side (<see cref="MdiTileOrientation.Vertical"/>) or stacked.</param>
        public static IReadOnlyList<Rect> Tile(int count, Size desktop, MdiTileOrientation orientation)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            List<Rect> tiles = new(count);
            if (count == 0)
            {
                return tiles;
            }

            int major = (int)Math.Ceiling(Math.Sqrt(count));
            for (int i = 0; i < count; i++)
            {
                if (orientation == MdiTileOrientation.Vertical)
                {
                    // Columns first: 'major' columns, each split into rows.
                    int columns = Math.Min(major, count);
                    int column = i % columns;
                    int row = i / columns;
                    int rowsInColumn = (count - column + columns - 1) / columns;
                    double width = desktop.Width / columns;
                    double height = desktop.Height / rowsInColumn;
                    tiles.Add(new Rect(column * width, row * height, width, height));
                }
                else
                {
                    int rows = Math.Min(major, count);
                    int row = i % rows;
                    int column = i / rows;
                    int columnsInRow = (count - row + rows - 1) / rows;
                    double width = desktop.Width / columnsInRow;
                    double height = desktop.Height / rows;
                    tiles.Add(new Rect(column * width, row * height, width, height));
                }
            }

            return tiles;
        }

        /// <summary>
        /// Moves <paramref name="bounds"/> so its title bar stays reachable: the top edge never goes above the desktop or
        /// below its bottom minus the title bar, and at least <paramref name="minimumVisible"/> pixels of the window
        /// stay inside the desktop horizontally. The size is not changed.
        /// </summary>
        /// <param name="bounds">The proposed window bounds.</param>
        /// <param name="desktop">The desktop size.</param>
        /// <param name="titleBarHeight">The height of the window's title bar.</param>
        /// <param name="minimumVisible">How much of the window must stay visible horizontally.</param>
        public static Rect KeepReachable(Rect bounds, Size desktop, double titleBarHeight, double minimumVisible = 48)
        {
            double visible = Math.Min(minimumVisible, bounds.Width);
            double minX = visible - bounds.Width;
            double maxX = Math.Max(minX, desktop.Width - visible);
            double maxY = Math.Max(0, desktop.Height - titleBarHeight);
            double x = Math.Clamp(bounds.X, minX, maxX);
            double y = Math.Clamp(bounds.Y, 0, maxY);
            return new Rect(x, y, bounds.Width, bounds.Height);
        }

        /// <summary>
        /// Returns the bounds after dragging the given <paramref name="edges"/> by <paramref name="delta"/>, never smaller
        /// than <paramref name="minimum"/>. The opposite edges stay where they are.
        /// </summary>
        /// <param name="start">The bounds when the drag started.</param>
        /// <param name="delta">How far the pointer moved since the drag started.</param>
        /// <param name="edges">The edges being dragged.</param>
        /// <param name="minimum">The minimum window size.</param>
        public static Rect Resize(Rect start, Vector delta, MdiResizeEdges edges, Size minimum)
        {
            double left = start.Left;
            double top = start.Top;
            double right = start.Right;
            double bottom = start.Bottom;
            if (edges.HasFlag(MdiResizeEdges.Left))
            {
                left = Math.Min(start.Left + delta.X, right - minimum.Width);
            }

            if (edges.HasFlag(MdiResizeEdges.Right))
            {
                right = Math.Max(start.Right + delta.X, left + minimum.Width);
            }

            if (edges.HasFlag(MdiResizeEdges.Top))
            {
                top = Math.Min(start.Top + delta.Y, bottom - minimum.Height);
            }

            if (edges.HasFlag(MdiResizeEdges.Bottom))
            {
                bottom = Math.Max(start.Bottom + delta.Y, top + minimum.Height);
            }

            return new Rect(left, top, right - left, bottom - top);
        }

        /// <summary>
        /// Returns where the minimized window in <paramref name="slot"/> is parked: in rows along the bottom of the
        /// desktop, left to right, the first row lowest.
        /// </summary>
        /// <param name="slot">Zero-based slot number.</param>
        /// <param name="desktop">The desktop size.</param>
        /// <param name="size">The size of a minimized window.</param>
        public static Rect MinimizedSlot(int slot, Size desktop, Size size)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(slot);
            int perRow = Math.Max(1, (int)Math.Floor(desktop.Width / size.Width));
            int row = slot / perRow;
            int column = slot % perRow;
            return new Rect(column * size.Width, Math.Max(0, desktop.Height - (row + 1) * size.Height), size.Width, size.Height);
        }
    }
}
