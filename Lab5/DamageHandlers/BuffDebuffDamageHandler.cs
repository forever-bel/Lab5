using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class BuffDebuffDamageHandler : AbstractDamageHandler
    {
        private double _multiplier;

        public BuffDebuffDamageHandler(double multiplier)
        {
            _multiplier = multiplier;
        }

        public override int handle(int incomingDamage)
        {
            GameLogger.getInstance().log(
                $"На персонажа наложен эффект, который модифицирует урон в {_multiplier} раз!");

            incomingDamage = (int)Math.Round(incomingDamage * _multiplier);

            GameLogger.getInstance().log($"Урон стал {incomingDamage}");
            return base.handle(incomingDamage);
        }
    }
}
