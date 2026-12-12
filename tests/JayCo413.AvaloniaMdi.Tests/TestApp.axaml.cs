using Avalonia;
using Avalonia.Headless;
using Avalonia.Markup.Xaml;

[assembly: Avalonia.Headless.AvaloniaTestApplication(typeof(JayCo413.AvaloniaMdi.Tests.TestApp))]
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace JayCo413.AvaloniaMdi.Tests
{
    /// <summary>The application the headless tests run in: Fluent plus the MDI theme.</summary>
    public partial class TestApp : Application
    {
        /// <summary>Configures the headless platform (used by the test framework).</summary>
        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<TestApp>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });

        /// <inheritdoc />
        public override void Initialize() => AvaloniaXamlLoader.Load(this);
    }
}
