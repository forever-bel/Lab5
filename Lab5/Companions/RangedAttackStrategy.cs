using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class RangedAttackStrategy : AttackStrategy
    {
        public void execute(Enemy enemy)
        {
            GameLogger.getInstance().log("Компаньон атакует издалека!");
            enemy.takeDamage(7);
        }
    }
}
