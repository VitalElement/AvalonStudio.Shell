using AvalonStudio.Extensibility.Dialogs;
using ReactiveUI;
using System.Diagnostics;
using System.Reactive;
using System.Reflection;

namespace ShellExampleApp
{
    public class AboutDialogViewModel : ModalDialogViewModelBase
    {
        public AboutDialogViewModel() : base("About", true, false)
        {
            OKCommand = ReactiveCommand.Create<Unit, Unit>(_ => { Close(); return Unit.Default; });
        }

        public override ReactiveCommand<Unit, Unit> OKCommand { get; protected set; }

        public string Version => FileVersionInfo.GetVersionInfo(Assembly.GetEntryAssembly().Location).FileVersion;	        
    }
}
