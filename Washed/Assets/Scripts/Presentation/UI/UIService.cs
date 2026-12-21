using System;
using System.Collections.Generic;
using System.Linq;

namespace DeadWater.Presentation.UI
{
    public sealed class UIService : IUIService, IDisposable
    {
        private readonly Stack<IScreenPresenter> _history = new();
        private IScreenPresenter _modal;
        private bool _disposed;

        public bool HasModal => _modal != null;
        public bool BlocksGameplayInput => HasModal || (_history.Count > 0 && _history.Peek().BlocksGameplayInput);
        public event Action NavigationChanged;

        // Preserve the previous presenter so back navigation restores its view state.
        public bool OpenScreen<T>(Func<T> createPresenter) where T : class, IScreenPresenter
        {
            ThrowIfDisposed();
            if (HasModal || _history.Any(screen => screen is T))
            {
                return false;
            }

            var next = createPresenter() ?? throw new InvalidOperationException("Missing screen presenter.");
            if (_history.Count > 0)
            {
                _history.Peek().SetScreenState(false, false);
            }

            _history.Push(next);
            next.SetScreenState(true, true);
            NavigationChanged?.Invoke();
            return true;
        }

        // Keep the current screen visible without allowing stacked dialogs.
        public bool OpenModal<T>(Func<T> createPresenter) where T : class, IScreenPresenter
        {
            ThrowIfDisposed();
            if (HasModal || _history.Count == 0)
            {
                return false;
            }

            _modal = createPresenter() ?? throw new InvalidOperationException("Missing dialog presenter.");
            _history.Peek().SetScreenState(true, false);
            _modal.SetScreenState(true, true);
            NavigationChanged?.Invoke();
            return true;
        }

        // Close the topmost presenter without removing the scene's root screen.
        public bool GoBack()
        {
            ThrowIfDisposed();
            if (HasModal)
            {
                _modal.Dispose();
                _modal = null;
            }
            else if (_history.Count > 1)
            {
                _history.Pop().Dispose();
            }
            else
            {
                return false;
            }

            _history.Peek().SetScreenState(true, true);
            NavigationChanged?.Invoke();
            return true;
        }

        // Release scene-owned presenters and their view callbacks on unload.
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            NavigationChanged = null;
            _modal?.Dispose();
            _modal = null;
            while (_history.Count > 0)
            {
                _history.Pop().Dispose();
            }
        }

        // Prevent stale callbacks from recreating screens after scene teardown.
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(UIService));
            }
        }
    }
}
