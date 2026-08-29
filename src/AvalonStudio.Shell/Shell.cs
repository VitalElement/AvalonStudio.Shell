using Avalonia;
using Avalonia.Controls;
using ReactiveUI.Avalonia;
using AvalonStudio.Extensibility;
using AvalonStudio.Shell.Extensibility.Platforms;
using Dock.Model.Core;

namespace AvalonStudio.Shell
{
    public static class Shell
	{
        public delegate void ShellAppMainDelegate(string[] args);

        public static void StartShellApp(this AppBuilder builder, string appName, ShellAppMainDelegate main, string[] args, IFactory layoutFactory = null)
		{
			builder
                .UseReactiveUI(_ => { })
                .AfterSetup(_ =>
			{
				Platform.AppName = appName;
				Platform.Initialise();

				var extensionManager = new ExtensionManager();
				var container = CompositionRoot.CreateContainer(extensionManager);

				IoC.Initialise(container);

				ShellViewModel.Instance = IoC.Get<ShellViewModel>();

				ShellViewModel.Instance.Initialise(layoutFactory);

                main(args);
			}).StartWithClassicDesktopLifetime(args, ShutdownMode.OnMainWindowClose);
		}
	}
}
