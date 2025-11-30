using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class WindfuryEnemyDecorator : BaseEnemyDecorator
    {
        public WindfuryEnemyDecorator(Enemy wrapee) : base(wrapee) { }

        public override string getName() => $"Обладающий Неистовством Ветра {base.getName()}";
        
        public override void attack(PlayableCharacter player)
        {
            base.attack(player);
            _logger.log("Неистовство ветра позволяет врагу атаковать второй раз!!!");
            base.attack(player);
        }
    }
}
