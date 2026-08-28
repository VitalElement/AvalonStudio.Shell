using AvalonStudio.Documents;
using AvalonStudio.MVVM;
using Dock.Model.Core;
using Dock.Model.Controls;
using Dock.Model.ReactiveUI.Core;
using ReactiveUI;
using System;
using System.Linq;

namespace AvalonStudio.Shell
{
	abstract class AvalonStudioTab<T> : DockableBase where T : IDockableViewModel
    {
        T _model;

        public AvalonStudioTab(T model)
        {
            _model = model;
            Context = model;
            Id = "ASTab";

            model.WhenAnyValue(x => x.Title)
                .Subscribe(title => Title = title);
        }

        public override bool OnClose()
        {
            return _model.OnClose();
        }

		public void OnOpen()
		{
			_model.OnOpen();
		}

        public override void OnSelected()
        {
            
        }

        public IDockable Clone()
        {
            return this;
        }
    }

    class AvalonStudioDocumentTab : AvalonStudioTab<IDocumentTabViewModel>, IDocument
    {
        public AvalonStudioDocumentTab(IDocumentTabViewModel model) : base(model)
        {
        }
    }

    class AvalonStudioToolTab : AvalonStudioTab<IToolViewModel>, ITool
    {
        public AvalonStudioToolTab(IToolViewModel model) : base (model)
        {
        }
    }

    public static class DockExtensions
    {
        public static IDockable Dock(this IDock dock, IDockableViewModel model, bool add = true)
        {
            IDockable currentTab = null;

            if (add)
            {
                if (model is IToolViewModel toolModel)
                {
                    currentTab = new AvalonStudioToolTab(toolModel);
                }
                else if(model is IDocumentTabViewModel documentModel)
                {
                    currentTab = new AvalonStudioDocumentTab(documentModel);
                }

                dock.Factory.AddDockable(dock, currentTab);
            }
            else
            {
                currentTab = dock.VisibleDockables.FirstOrDefault(v => v.Context == model);

                if (currentTab != null)
                {
                    dock.Factory.InitDockable(currentTab, currentTab.Owner);
                }
            }

            return currentTab;
        }
    }
}
