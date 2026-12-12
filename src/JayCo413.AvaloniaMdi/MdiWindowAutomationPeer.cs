using Avalonia.Automation.Peers;

namespace JayCo413.AvaloniaMdi
{
    /// <summary>
    /// Exposes an <see cref="MdiWindow"/> to screen readers and UI Automation as a window named after its title, so
    /// accessibility tools and UI tests can find each document window and the caption buttons inside it.
    /// </summary>
    /// <param name="owner">The window.</param>
    public class MdiWindowAutomationPeer(MdiWindow owner) : ControlAutomationPeer(owner)
    {
        /// <inheritdoc />
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Window;

        /// <inheritdoc />
        protected override string? GetNameCore()
        {
            string? name = base.GetNameCore();
            return string.IsNullOrEmpty(name) ? ((MdiWindow)Owner).Title : name;
        }

        /// <inheritdoc />
        protected override bool IsContentElementCore() => true;

        /// <inheritdoc />
        protected override bool IsControlElementCore() => true;
    }
}
