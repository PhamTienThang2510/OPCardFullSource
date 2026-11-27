using System;
using System.Collections.Generic;

namespace Game.Client.Core
{
    /// <summary>Minimal service locator: one instance per type, registered by the Bootstrap.</summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new Dictionary<Type, object>();

        public static void Register<T>(T service) where T : class => Services[typeof(T)] = service;

        public static T Get<T>() where T : class =>
            Services.TryGetValue(typeof(T), out var s) ? (T)s : throw new InvalidOperationException($"Service {typeof(T).Name} not registered");

        public static bool TryGet<T>(out T service) where T : class
        {
            if (Services.TryGetValue(typeof(T), out var s)) { service = (T)s; return true; }
            service = null;
            return false;
        }

        public static void Clear() => Services.Clear();
    }

    /// <summary>Typed publish/subscribe for decoupled UI updates.</summary>
    public sealed class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _handlers = new Dictionary<Type, List<Delegate>>();

        public void Subscribe<T>(Action<T> handler)
        {
            if (!_handlers.TryGetValue(typeof(T), out var list)) _handlers[typeof(T)] = list = new List<Delegate>();
            list.Add(handler);
        }

        public void Unsubscribe<T>(Action<T> handler)
        {
            if (_handlers.TryGetValue(typeof(T), out var list)) list.Remove(handler);
        }

        public void Publish<T>(T evt)
        {
            if (!_handlers.TryGetValue(typeof(T), out var list)) return;
            foreach (var h in list.ToArray()) ((Action<T>)h)(evt);
        }
    }

    /// <summary>Fired by StateCache whenever server state is applied.</summary>
    public struct StateChanged { }
}
