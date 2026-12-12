using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;

namespace JayCo413.AvaloniaMdi.Tests
{
    /// <summary>Renders the default theme with Skia and checks real pixels.</summary>
    public sealed class MdiRenderingTests
    {
        [AvaloniaFact]
        public void TheDefaultThemeDrawsTheDesktopAndTheTitleBars()
        {
            MdiDesktop desktop = new();
            Window host = new() { Width = 800, Height = 600, Content = desktop };
            host.Show();
            Dispatcher.UIThread.RunJobs();
            MdiWindow back = new() { Title = "Inactive window", Left = 40, Top = 40, Width = 360, Height = 240, Content = new TextBlock { Text = "Behind" } };
            MdiWindow front = new() { Title = "Active window", Left = 300, Top = 200, Width = 360, Height = 240, Content = new TextBlock { Text = "In front" } };
            desktop.Show(back);
            desktop.Show(front);
            MdiWindow minimized = new() { Title = "Minimized", Width = 300, Height = 200 };
            desktop.Show(minimized);
            minimized.Minimize();
            Dispatcher.UIThread.RunJobs();

            Assert.True(front.IsActive, "minimizing the active window activates the front-most open one");
            using WriteableBitmap frame = Capture(host);
            string path = Path.Combine(Path.GetTempPath(), "JayCo413.AvaloniaMdi.Tests", "default-theme.png");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            frame.Save(path, PngBitmapEncoderOptions.Default);

            Assert.Equal((0xA8, 0xA8, 0xA8), Pixel(frame, 780, 20));          // desktop
            (int r, int g, int b) activeTitle = Pixel(frame, 306, 204);          // top row, left end of the active gradient: navy
            Assert.True(activeTitle.b > activeTitle.r + 40, $"active title {activeTitle}");
            (int r, int g, int b) inactiveTitle = Pixel(frame, 46, 44);            // top row, left end of the inactive gradient: grey
            Assert.True(Math.Abs(inactiveTitle.r - inactiveTitle.b) < 12, $"inactive title {inactiveTitle}");
            host.Close();
        }

        private static WriteableBitmap Capture(Window host)
        {
            Bitmap frame = host.CaptureRenderedFrame() ?? throw new InvalidOperationException("No frame rendered.");
            WriteableBitmap copy = new(frame.PixelSize, frame.Dpi, frame.Format ?? PixelFormat.Bgra8888, AlphaFormat.Premul);
            using (ILockedFramebuffer buffer = copy.Lock())
            {
                frame.CopyPixels(new PixelRect(frame.PixelSize), buffer.Address, buffer.RowBytes * buffer.Size.Height, buffer.RowBytes);
            }

            frame.Dispose();
            return copy;
        }

        private static unsafe (int R, int G, int B) Pixel(WriteableBitmap bitmap, int x, int y)
        {
            using ILockedFramebuffer buffer = bitmap.Lock();
            byte* row = (byte*)buffer.Address + (y * buffer.RowBytes);
            byte* p = row + (x * 4);
            return buffer.Format == PixelFormat.Rgba8888 ? (p[0], p[1], p[2]) : (p[2], p[1], p[0]);
        }
    }
}
