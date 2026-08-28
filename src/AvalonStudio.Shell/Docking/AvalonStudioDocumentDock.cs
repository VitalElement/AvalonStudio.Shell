using AvalonStudio.Shell;
using Dock.Model.Core;
using Dock.Model.Controls;
using Dock.Model.ReactiveUI.Controls;

namespace AvalonStudio.Docking
{
	public class AvalonStudioDocumentDock : DocumentDock
    {
        public override bool OnClose()
        {
            ShellViewModel.Instance.RemoveDock(this);
            return base.OnClose();
        }

        public IDockable Clone()
        {
            return this;
        }
    }
}
