using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Lab3
{
    public class Companion
    {
        private AttackStrategy _attackStrategy;

        public Companion(CharacterClass companionToClass)
        {
            switch (companionToClass)
            {
                case CharacterClass.MAGE:
                    _attackStrategy = new MeleeAttackStrategy();
                    break;
                case CharacterClass.WARRIOR:
                    _attackStrategy = new RangedAttackStrategy();
                    break;
                case CharacterClass.THIEF:
                    bool roll = new Random().Next(2) == 1;
                    if (roll) _attackStrategy = new MeleeAttackStrategy();
                    else _attackStrategy = new RangedAttackStrategy();
                    break;
                default:
                    throw new ArgumentException();
            }
        }

        public void attack(Enemy enemy)
        {
            _attackStrategy.execute(enemy);
        }
    }
}
