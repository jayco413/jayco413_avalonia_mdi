using Avalonia;

namespace JayCo413.AvaloniaMdi.Tests
{
    public sealed class MdiLayoutTests
    {
        private static readonly Size Desktop = new(1000, 700);

        [Fact]
        public void CascadeStepsDownAndRight()
        {
            Rect first = MdiLayout.Cascade(0, Desktop, new Size(400, 300));
            Rect second = MdiLayout.Cascade(1, Desktop, new Size(400, 300));
            Assert.Equal(new Rect(0, 0, 400, 300), first);
            Assert.Equal(new Rect(MdiLayout.DefaultCascadeStep, MdiLayout.DefaultCascadeStep, 400, 300), second);
        }

        [Fact]
        public void CascadeStartsAgainBeforeLeavingTheDesktop()
        {
            Size size = new(400, 300);
            for (int i = 0; i < 100; i++)
            {
                Rect slot = MdiLayout.Cascade(i, Desktop, size);
                Assert.True(slot.Right <= Desktop.Width && slot.Bottom <= Desktop.Height, $"slot {i} = {slot}");
            }

            Assert.Equal(0, MdiLayout.Cascade(16, Desktop, size).X);
        }

        [Fact]
        public void CascadeShrinksAWindowLargerThanTheDesktop()
        {
            Assert.Equal(new Rect(0, 0, 1000, 700), MdiLayout.Cascade(3, Desktop, new Size(5000, 5000)));
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(5)]
        [InlineData(7)]
        public void TilesCoverTheDesktopWithoutOverlapping(int count)
        {
            foreach (MdiTileOrientation orientation in Enum.GetValues<MdiTileOrientation>())
            {
                IReadOnlyList<Rect> tiles = MdiLayout.Tile(count, Desktop, orientation);
                Assert.Equal(count, tiles.Count);
                Assert.Equal(Desktop.Width * Desktop.Height, tiles.Sum(t => t.Width * t.Height), 3);
                for (int a = 0; a < count; a++)
                {
                    Assert.True(new Rect(Desktop).Contains(tiles[a].Deflate(0.01)), $"{orientation} tile {a} outside: {tiles[a]}");
                    for (int b = a + 1; b < count; b++)
                    {
                        Assert.False(tiles[a].Deflate(0.01).Intersects(tiles[b].Deflate(0.01)), $"{orientation} tiles {a} and {b} overlap");
                    }
                }
            }
        }

        [Fact]
        public void TwoVerticalTilesStandSideBySide()
        {
            IReadOnlyList<Rect> tiles = MdiLayout.Tile(2, Desktop, MdiTileOrientation.Vertical);
            Assert.Equal(new Rect(0, 0, 500, 700), tiles[0]);
            Assert.Equal(new Rect(500, 0, 500, 700), tiles[1]);
        }

        [Fact]
        public void TwoHorizontalTilesAreStacked()
        {
            IReadOnlyList<Rect> tiles = MdiLayout.Tile(2, Desktop, MdiTileOrientation.Horizontal);
            Assert.Equal(new Rect(0, 0, 1000, 350), tiles[0]);
            Assert.Equal(new Rect(0, 350, 1000, 350), tiles[1]);
        }

        [Fact]
        public void NoWindowsNoTiles() => Assert.Empty(MdiLayout.Tile(0, Desktop, MdiTileOrientation.Vertical));

        [Theory]
        [InlineData(-50, -80, -50, 0)]
        [InlineData(-390, 10, -352, 10)]
        [InlineData(990, 690, 952, 680)]
        [InlineData(300, 200, 300, 200)]
        public void KeepReachableLeavesTheTitleBarOnTheDesktop(double x, double y, double expectedX, double expectedY)
        {
            Rect kept = MdiLayout.KeepReachable(new Rect(x, y, 400, 300), Desktop, titleBarHeight: 20);
            Assert.Equal(new Rect(expectedX, expectedY, 400, 300), kept);
        }

        [Theory]
        [InlineData(MdiResizeEdges.Right, 50, 0, 100, 100, 250, 200)]
        [InlineData(MdiResizeEdges.Bottom, 0, 40, 100, 100, 200, 240)]
        [InlineData(MdiResizeEdges.Left, 30, 0, 130, 100, 170, 200)]
        [InlineData(MdiResizeEdges.Top, 0, -20, 100, 80, 200, 220)]
        [InlineData(MdiResizeEdges.Right | MdiResizeEdges.Bottom, 10, 10, 100, 100, 210, 210)]
        [InlineData(MdiResizeEdges.Left | MdiResizeEdges.Top, -10, -10, 90, 90, 210, 210)]
        public void ResizeMovesOnlyTheDraggedEdges(MdiResizeEdges edges, double dx, double dy, double x, double y, double w, double h)
        {
            Rect result = MdiLayout.Resize(new Rect(100, 100, 200, 200), new Vector(dx, dy), edges, new Size(50, 50));
            Assert.Equal(new Rect(x, y, w, h), result);
        }

        [Fact]
        public void ResizeNeverGoesBelowTheMinimum()
        {
            Size minimum = new(120, 60);
            Assert.Equal(new Rect(100, 100, 120, 200), MdiLayout.Resize(new Rect(100, 100, 200, 200), new Vector(-500, 0), MdiResizeEdges.Right, minimum));
            Assert.Equal(new Rect(180, 100, 120, 200), MdiLayout.Resize(new Rect(100, 100, 200, 200), new Vector(500, 0), MdiResizeEdges.Left, minimum));
            Assert.Equal(new Rect(100, 240, 200, 60), MdiLayout.Resize(new Rect(100, 100, 200, 200), new Vector(0, 900), MdiResizeEdges.Top, minimum));
        }

        [Fact]
        public void MinimizedWindowsParkInRowsAlongTheBottom()
        {
            Size size = new(180, 28);
            Assert.Equal(new Rect(0, 672, 180, 28), MdiLayout.MinimizedSlot(0, Desktop, size));
            Assert.Equal(new Rect(180, 672, 180, 28), MdiLayout.MinimizedSlot(1, Desktop, size));
            Assert.Equal(new Rect(0, 644, 180, 28), MdiLayout.MinimizedSlot(5, Desktop, size));
        }

        [Theory]
        [InlineData("PART_ResizeLeft", MdiResizeEdges.Left)]
        [InlineData("PART_ResizeBottomRight", MdiResizeEdges.Bottom | MdiResizeEdges.Right)]
        [InlineData("PART_ResizeTopLeft", MdiResizeEdges.Top | MdiResizeEdges.Left)]
        [InlineData("PART_Something", MdiResizeEdges.None)]
        public void ResizePartNamesMapToEdges(string name, MdiResizeEdges expected)
        {
            Assert.Equal(expected, MdiWindow.ParseEdges(name));
        }
    }
}
