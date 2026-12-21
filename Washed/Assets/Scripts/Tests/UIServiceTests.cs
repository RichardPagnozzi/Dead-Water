using System;
using DeadWater.Presentation.UI;
using NUnit.Framework;

namespace DeadWater.Tests
{
    public sealed class UIServiceTests
    {
        private class TestScreen : IScreenPresenter
        {
            public bool BlocksGameplayInput { get; set; } = true;
            public bool Visible { get; private set; }
            public bool Interactive { get; private set; }
            public int DisposalCount { get; private set; }

            // Record both presentation flags without constructing a Unity panel.
            public void SetScreenState(bool visible, bool interactive)
            {
                Visible = visible;
                Interactive = interactive;
            }

            // Count releases so double disposal fails the test.
            public void Dispose() => DisposalCount++;
        }

        private sealed class HomeScreen : TestScreen { }
        private sealed class LogScreen : TestScreen { }

        // Verify that menus and modals block gameplay until the HUD regains control.
        [Test]
        public void NavigationUpdatesGameplayInputOwnership()
        {
            using var navigation = new UIService();
            var changes = new System.Collections.Generic.List<bool>();
            navigation.NavigationChanged += () => changes.Add(navigation.BlocksGameplayInput);
            Assert.IsFalse(navigation.BlocksGameplayInput);
            navigation.OpenScreen(() => new HomeScreen { BlocksGameplayInput = false });
            navigation.OpenScreen(() => new LogScreen());
            navigation.GoBack();
            navigation.OpenModal(() => new TestScreen());
            navigation.GoBack();
            CollectionAssert.AreEqual(new[] { false, true, false, true, false }, changes);
        }

        // Verify that back navigation restores the original presenter instance.
        [Test]
        public void BackRestoresPreviousScreenAndProtectsRoot()
        {
            using var navigation = new UIService();
            var home = new HomeScreen();
            var log = new LogScreen();
            navigation.OpenScreen(() => home);
            navigation.OpenScreen(() => log);
            Assert.IsFalse(home.Visible);
            Assert.IsTrue(log.Interactive);
            Assert.IsTrue(navigation.GoBack());
            Assert.AreEqual(1, log.DisposalCount);
            Assert.IsTrue(home.Visible && home.Interactive);
            Assert.IsFalse(navigation.GoBack());
        }

        // Avoid constructing a duplicate view even when the original is hidden.
        [Test]
        public void DuplicateScreenFactoriesAreSkipped()
        {
            using var navigation = new UIService();
            navigation.OpenScreen(() => new HomeScreen());
            navigation.OpenScreen(() => new LogScreen());
            Assert.IsFalse(navigation.OpenScreen<HomeScreen>(() => throw new InvalidOperationException()));
        }

        // Ensure a modal blocks background controls and consumes the first back request.
        [Test]
        public void ModalBlocksUnderlyingScreenUntilDismissed()
        {
            using var navigation = new UIService();
            var home = new HomeScreen();
            var modal = new TestScreen();
            navigation.OpenScreen(() => home);
            Assert.IsTrue(navigation.OpenModal(() => modal));
            Assert.IsTrue(home.Visible && !home.Interactive);
            Assert.IsFalse(navigation.OpenScreen(() => new LogScreen()));
            Assert.IsFalse(navigation.OpenModal(() => new TestScreen()));
            Assert.IsTrue(navigation.GoBack());
            Assert.IsFalse(navigation.HasModal);
            Assert.IsTrue(home.Interactive);
            Assert.AreEqual(1, modal.DisposalCount);
        }

        // Release hidden screens and open dialogs exactly once on scene unload.
        [Test]
        public void SceneDisposalReleasesEveryPresenter()
        {
            var navigation = new UIService();
            var home = new HomeScreen();
            var log = new LogScreen();
            var modal = new TestScreen();
            navigation.OpenScreen(() => home);
            navigation.OpenScreen(() => log);
            navigation.OpenModal(() => modal);
            navigation.Dispose();
            navigation.Dispose();
            Assert.AreEqual(1, home.DisposalCount);
            Assert.AreEqual(1, log.DisposalCount);
            Assert.AreEqual(1, modal.DisposalCount);
            Assert.Throws<ObjectDisposedException>(() => navigation.GoBack());
        }
    }
}
