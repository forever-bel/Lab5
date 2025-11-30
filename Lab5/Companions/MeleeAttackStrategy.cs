using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class MeleeAttackStrategy : AttackStrategy
    {
        public void execute(Enemy enemy)
        {
            GameLogger.getInstance().log("Компаньон атакует в ближнем бою!");
            enemy.takeDamage(10);
        }
    }
}
