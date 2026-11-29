using System;
using System.Collections.Generic;

namespace Game.Core
{
    public sealed class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> subscriptions = new Dictionary<Type, List<Delegate>>();

        public void Subscribe<TEvent>(Action<TEvent> handler)
        {
            if (handler == null)
                throw new ArgumentNullException(nameof(handler));

            Type eventType = typeof(TEvent);
            if (!subscriptions.TryGetValue(eventType, out List<Delegate> handlers))
            {
                handlers = new List<Delegate>();
                subscriptions.Add(eventType, handlers);
            }

            handlers.Add(handler);
        }

        public void Unsubscribe<TEvent>(Action<TEvent> handler)
        {
            if (handler == null)
                throw new ArgumentNullException(nameof(handler));
            if (!subscriptions.TryGetValue(typeof(TEvent), out List<Delegate> handlers))
                return;

            handlers.Remove(handler);
            if (handlers.Count == 0)
                subscriptions.Remove(typeof(TEvent));
        }

        public void Publish<TEvent>(TEvent gameEvent)
        {
            if (!subscriptions.TryGetValue(typeof(TEvent), out List<Delegate> handlers))
                return;

            Delegate[] snapshot = handlers.ToArray();
            for (int i = 0; i < snapshot.Length; i++)
                ((Action<TEvent>)snapshot[i])(gameEvent);
        }
    }
}
