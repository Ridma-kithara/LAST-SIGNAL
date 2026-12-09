using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastSignal.Core
{
    /// <summary>
    /// One typed event bus for cross-system communication. Same-object local
    /// callbacks may remain as C# events, but systems in different assemblies
    /// use this bus instead of holding references to each other.
    ///
    /// The bus is deliberately small: strongly typed payloads, deterministic
    /// subscription order, safe unsubscribe during dispatch, and one failing
    /// handler cannot stop the remaining handlers.
    /// </summary>
    public static class GameEventBus
    {
        private static readonly Dictionary<Type, Delegate> Handlers =
            new Dictionary<Type, Delegate>();

        /// <summary>Subscribes a handler and returns a disposable token.</summary>
        public static IDisposable Subscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            Type type = typeof(T);
            if (Handlers.TryGetValue(type, out Delegate existing))
                Handlers[type] = Delegate.Combine(existing, handler);
            else
                Handlers[type] = handler;
            return new Subscription<T>(handler);
        }

        /// <summary>Removes a handler. Safe to call more than once.</summary>
        public static void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            if (handler == null) return;
            Type type = typeof(T);
            if (!Handlers.TryGetValue(type, out Delegate existing)) return;
            Delegate remaining = Delegate.Remove(existing, handler);
            if (remaining == null) Handlers.Remove(type);
            else Handlers[type] = remaining;
        }

        /// <summary>Publishes one typed event to every current subscriber.</summary>
        public static void Publish<T>(T payload) where T : struct
        {
            if (!Handlers.TryGetValue(typeof(T), out Delegate existing)) return;
            Delegate[] snapshot = existing.GetInvocationList();
            for (int i = 0; i < snapshot.Length; i++)
            {
                if (snapshot[i] is not Action<T> handler) continue;
                try
                {
                    handler(payload);
                }
                catch (Exception exception)
                {
                    // A broken listener must not prevent the rest of the
                    // systems from receiving the event. The log keeps the
                    // failure visible without corrupting the dispatch loop.
                    Debug.LogException(exception);
                }
            }
        }

        /// <summary>Number of handlers currently bound to one event type.</summary>
        public static int HandlerCount<T>() where T : struct
        {
            if (!Handlers.TryGetValue(typeof(T), out Delegate existing)) return 0;
            return existing.GetInvocationList().Length;
        }

        /// <summary>Clears all subscriptions. Tests call this between cases.</summary>
        public static void ResetForTests()
        {
            Handlers.Clear();
        }

        private sealed class Subscription<T> : IDisposable where T : struct
        {
            private Action<T> handler;

            public Subscription(Action<T> handler)
            {
                this.handler = handler;
            }

            public void Dispose()
            {
                if (handler == null) return;
                Unsubscribe(handler);
                handler = null;
            }
        }
    }
}
