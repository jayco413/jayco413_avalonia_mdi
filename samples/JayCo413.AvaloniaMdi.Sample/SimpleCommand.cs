using System.Windows.Input;

namespace JayCo413.AvaloniaMdi.Sample
{
    internal sealed class SimpleCommand(Action execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => execute();
    }
}
