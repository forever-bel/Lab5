using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class LegendaryEnemyDecorator : BaseEnemyDecorator
    {
        private static int ADDITIONAL_DAMAGE = 20;

        public LegendaryEnemyDecorator(Enemy wrapee) : base(wrapee) { }

        public override string getName() => $"Легендарный {base.getName()}";

        public override void attack(PlayableCharacter player)
        {
            base.attack(player);
            _logger.log("Враг легендарный и наносит дополнительный урон!!!");
            player.takeDamage(ADDITIONAL_DAMAGE);
        }
    }
}
