using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.VisualTree;
using Avalonia.Xaml.Interactivity;
using System;
using System.Collections.Generic;
using System.Reactive.Disposables;
using System.Runtime.CompilerServices;

namespace AvalonStudio.Utils.Behaviors
{
    public class OpenCloseWindowBehavior : Behavior<Control>
    {
        private static readonly ConditionalWeakTable<object, WindowRegistry> OpenWindows = new();

        private CompositeDisposable _disposables;
        private Window _currentWindow;

        protected override void OnAttached()
        {
            base.OnAttached();

            _disposables = new CompositeDisposable {
            this.GetObservable(IsOpenProperty).Subscribe(open =>
            {
                if (open)
                {
                    OpenWindow();
                }
                else
                {
                    CloseWindow();
                }
            })};
        }

        private void OpenWindow()
        {
            if (_currentWindow?.IsVisible == true)
            {
                return;
            }

            _currentWindow = null;

            var dataContext = DataContext ?? AssociatedObject.DataContext;
            var windowType = WindowType ?? typeof(Window);
            WindowRegistry registry = null;

            if (dataContext != null)
            {
                registry = OpenWindows.GetValue(dataContext, _ => new WindowRegistry());

                if (registry.TryGet(windowType, out var existingWindow) && existingWindow.IsVisible)
                {
                    _currentWindow = existingWindow;
                    existingWindow.Activate();
                    return;
                }
            }

            _currentWindow = Activator.CreateInstance(windowType) as Window;
            _currentWindow.DataContext = dataContext;

            if (registry != null)
            {
                var window = _currentWindow;
                registry.Set(windowType, window);
                window.Closed += (_, _) => registry.Remove(windowType, window);
            }

            var mainWindow = TopLevel.GetTopLevel(AssociatedObject) as Window;
            _currentWindow.ShowDialog(mainWindow);
        }

        private void CloseWindow()
        {
            _currentWindow?.Close();
            _currentWindow = null;
        }

        protected override void OnDetaching()
        {
            _disposables.Dispose();

            base.OnDetaching();
        }

        private sealed class WindowRegistry
        {
            private readonly Dictionary<Type, WeakReference<Window>> _windows = new();

            public bool TryGet(Type windowType, out Window window)
            {
                window = null;

                return _windows.TryGetValue(windowType, out var reference)
                    && reference.TryGetTarget(out window);
            }

            public void Set(Type windowType, Window window)
            {
                _windows[windowType] = new WeakReference<Window>(window);
            }

            public void Remove(Type windowType, Window window)
            {
                if (TryGet(windowType, out var currentWindow) && ReferenceEquals(currentWindow, window))
                {
                    _windows.Remove(windowType);
                }
            }
        }

        public static readonly StyledProperty<Type> WindowTypeProperty =
            AvaloniaProperty.Register<OpenCloseWindowBehavior, Type>(nameof(WindowType), defaultBindingMode: BindingMode.TwoWay);

        public Type WindowType
        {
            get => GetValue(WindowTypeProperty);
            set => SetValue(WindowTypeProperty, value);
        }

        public static readonly StyledProperty<bool> IsOpenProperty =
            AvaloniaProperty.Register<OpenCloseWindowBehavior, bool>(nameof(IsOpen), defaultBindingMode: BindingMode.TwoWay);

        public bool IsOpen
        {
            get => GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        public static readonly StyledProperty<object> DataContextProperty =
            AvaloniaProperty.Register<OpenCloseWindowBehavior, object>(nameof(DataContext), defaultBindingMode: BindingMode.TwoWay);

        public object DataContext
        {
            get => GetValue(DataContextProperty);
            set => SetValue(DataContextProperty, value);
        }
    }
}
