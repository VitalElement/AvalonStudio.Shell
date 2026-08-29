using Avalonia;
using Avalonia.Xaml.Interactivity;
using System.Windows.Input;

namespace AvalonStudio.Utils.Behaviors
{
    // Avalonia properties must be owned by a non-generic type so they can be
    // resolved reliably by XAML.
    internal sealed class CommandBasedBehaviorProperties : AvaloniaObject
    {
        public static readonly StyledProperty<ICommand> CommandProperty =
            AvaloniaProperty.Register<CommandBasedBehaviorProperties, ICommand>("Command");

        public static readonly StyledProperty<object> CommandParameterProperty =
            AvaloniaProperty.Register<CommandBasedBehaviorProperties, object>("CommandParameter");
    }

    public class CommandBasedBehavior<T> : Behavior<T> where T : AvaloniaObject
    {
        public static readonly StyledProperty<ICommand> CommandProperty =
            CommandBasedBehaviorProperties.CommandProperty;

        public static readonly StyledProperty<object> CommandParameterProperty =
            CommandBasedBehaviorProperties.CommandParameterProperty;

        /// <summary>
        /// Gets or sets an <see cref="ICommand"/> to be invoked when the button is clicked.
        /// </summary>
        public ICommand Command
        {
            get => GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        /// <summary>
        /// Gets or sets a parameter to be passed to the <see cref="Command"/>.
        /// </summary>
        public object CommandParameter
        {
            get { return GetValue(CommandParameterProperty); }
            set { SetValue(CommandParameterProperty, value); }
        }

        protected bool ExecuteCommand()
        {
            if (Command != null)
            {
                Command.Execute(CommandParameter);
                return true;
            }

            return false;
        }
    }
}
