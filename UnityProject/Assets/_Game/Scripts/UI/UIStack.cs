using System.Collections.Generic;
using UnityEngine;

namespace Game.Client.UI
{
    /// <summary>A full-screen UI page. Built once when pushed, destroyed when popped.</summary>
    public abstract class UIScreen
    {
        protected GameApp App { get; private set; }
        public RectTransform Root { get; private set; }
        internal virtual bool ShowsPreviousScreen => false;

        /// <summary>Background colour; transparent screens (e.g. the battle HUD) let the 3D scene show.</summary>
        protected virtual Color Background => UIFactory.PanelColor;

        internal void Create(GameApp app, Transform parent)
        {
            App = app;
            Root = UIFactory.Panel(parent, GetType().Name, Background, Vector2.zero, Vector2.one);
            Build(Root);
        }

        protected abstract void Build(RectTransform root);

        /// <summary>Re-read StateCache into widgets; called on show and whenever server state changes.</summary>
        public virtual void Refresh() { }

        public virtual void OnHide() { }

        /// <summary>Per-frame update for the visible screen (timers).</summary>
        public virtual void Tick() { }

        internal void Destroy()
        {
            OnHide();
            if (Root != null) Object.Destroy(Root.gameObject);
            Root = null;
        }

        /// <summary>Standard header: title, optional back button.</summary>
        protected RectTransform Header(RectTransform root, string title, bool back = true)
        {
            var bar = UIFactory.Panel(root, "Header", new Color(0.06f, 0.07f, 0.1f, 1f), new Vector2(0, 0.89f), Vector2.one);
            UIFactory.Label(bar, title, 34, TextAnchor.MiddleCenter, UIFactory.Gold);
            if (back) UIFactory.Button(bar, "< Quay lại", () => App.UI.Pop(), UIFactory.CardColor).At(0.01f, 0.1f, 0.16f, 0.9f);
            return bar;
        }
    }

    /// <summary>Screen stack (ARCHITECTURE §2 UIStack). Only the top screen is visible.</summary>
    public sealed class UIStack
    {
        private readonly List<UIScreen> _stack = new List<UIScreen>();
        private readonly GameApp _app;
        private readonly Transform _parent;

        public UIStack(GameApp app, Transform parent)
        {
            _app = app;
            _parent = parent;
        }

        public UIScreen Top => _stack.Count > 0 ? _stack[_stack.Count - 1] : null;
        public int Count => _stack.Count;

        public T Push<T>(T screen) where T : UIScreen
        {
            if (Top != null && !screen.ShowsPreviousScreen) Top.Root.gameObject.SetActive(false);
            screen.Create(_app, _parent);
            _stack.Add(screen);
            screen.Refresh();
            return screen;
        }

        public void Pop()
        {
            if (_stack.Count <= 1) return; // never pop the last screen
            var top = Top;
            _stack.RemoveAt(_stack.Count - 1);
            top.Destroy();
            Top.Root.gameObject.SetActive(true);
            Top.Refresh();
        }

        public void PopTo<T>() where T : UIScreen
        {
            int index = _stack.FindLastIndex(screen => screen is T);
            if (index < 0 || index == _stack.Count - 1) return;
            for (int i = _stack.Count - 1; i > index; i--)
            {
                _stack[i].Destroy();
                _stack.RemoveAt(i);
            }
            Top.Root.gameObject.SetActive(true);
            Top.Refresh();
        }

        public T Replace<T>(T screen) where T : UIScreen
        {
            foreach (var s in _stack) s.Destroy();
            _stack.Clear();
            return Push(screen);
        }

        public void RefreshTop() => Top?.Refresh();
    }
}
