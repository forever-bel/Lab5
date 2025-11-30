using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class BaseEnemyDecorator : Enemy
    {
        private Enemy _wrapee;
        protected GameLogger _logger;

        public BaseEnemyDecorator(Enemy wrapee)
        {
            _wrapee = wrapee;
            _logger = GameLogger.getInstance();
        }

        public override string getName() => _wrapee.getName();
        public override int getHealth() => _wrapee.getHealth();
        public override bool isAlive() => _wrapee.isAlive();

        public override void takeDamage(int damage)
        {
            _wrapee.takeDamage(damage);
        }

        public override void attack(PlayableCharacter player)
        {
            _wrapee.attack(player);
        }
    }
}
