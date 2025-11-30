using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab3
{
    public class GameEventPublisher
    {
        private readonly Dictionary<GameEvent, List<GameEventListener>> gameEventsListeners =
            new Dictionary<GameEvent, List<GameEventListener>>();

        public void Subscribe(GameEvent typeToSubscribeTo, GameEventListener subscriber)
        {
            if (!gameEventsListeners.TryGetValue(typeToSubscribeTo, out var eventListeners))
            {
                eventListeners = new List<GameEventListener>();
                gameEventsListeners[typeToSubscribeTo] = eventListeners;
            }

            eventListeners.Add(subscriber);
        }

        public void NotifyAll(GameEvent notifyEventType, PlayerProfile playerProfile)
        {
            if (!gameEventsListeners.TryGetValue(notifyEventType, out var eventListeners))
                return;

            foreach (var listener in eventListeners)
            {
                listener.update(notifyEventType, playerProfile);
            }
        }
    }
}
