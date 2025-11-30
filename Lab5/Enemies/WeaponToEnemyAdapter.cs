using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;

namespace Lab3
{
    public class WeaponToEnemyAdapter : Enemy
    {
        private static double DISPEL_PROBABILITY = 0.2;
        private GameLogger _logger;
        private Weapon _weapon;

        public WeaponToEnemyAdapter(Weapon weapon)
        {
            _logger = GameLogger.getInstance();
            _name = "Магическое оружие";
            _health = 50;
            _weapon = weapon;
        }

        public override void takeDamage(int damage)
        {
            _logger.log($"{_name} получает {damage} урона!");
            _health -= damage;

            double dispelRoll = new Random().NextDouble();
            if (dispelRoll <= DISPEL_PROBABILITY)
            {
                _logger.log("Атака рассеяла заклятие с оружия!");
                _health = 0;
            }

            if (_health > 0) _logger.log($"У {_name} осталось {_health} здоровья");
        }

        public override void attack(PlayableCharacter player)
        {
            _logger.log($"{_name} атакует {player.getName()}!");
            player.takeDamage(_damage);
        }
    }
}
