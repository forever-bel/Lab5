using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class BarrierDamageHandler : AbstractDamageHandler
    {
        private int _barrierHealth;

        public BarrierDamageHandler(int barrierHealth)
        {
            _barrierHealth = barrierHealth;
        }

        public override int handle(int incomingDamage)
        {
            if (_barrierHealth == 0)
            {
                GameLogger.getInstance().log("Барьер персонажа не может заблокировать урон");
                return base.handle(incomingDamage);
            }

            GameLogger.getInstance().log($"У персонажа есть барьер с прочностью {_barrierHealth}");
            if (_barrierHealth >= incomingDamage)
            {
                _barrierHealth -= incomingDamage;
                GameLogger.getInstance().log("Барьер полностью поглотил урон");
                GameLogger.getInstance().log("Урон стал 0");
                return base.handle(0);
            }

            incomingDamage -= _barrierHealth;
            _barrierHealth = 0;
            GameLogger.getInstance().log("Барьер персонажа был рассеян");
            GameLogger.getInstance().log($"Урон стал {incomingDamage}");
            return base.handle(incomingDamage);
        }
    }
}
