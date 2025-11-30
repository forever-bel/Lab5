using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class GameConsoleEventListener : GameEventListener
    {
        public void update(GameEvent @event, PlayerProfile playerProfile)
        {
            Console.WriteLine($"В игре произошло событие: {@event}, для игрока {playerProfile.getName()}");
        }
    }
}
