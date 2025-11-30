using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class HauntedManor : Location
    {
        private WeaponEquipmentFacade _weaponEquipmentFacade;
        public const string _name = "проклятый особняк";

        public HauntedManor()
        {
            Array classes = Enum.GetValues(typeof(CharacterClass));
            int randomIndex = new Random().Next(classes.Length);
            CharacterClass randomClass = (CharacterClass)classes.GetValue(randomIndex);
            _weaponEquipmentFacade = new WeaponEquipmentFacade(randomClass);
        }

        protected override Enemy spawnEnemy()
        {
            Weapon weapon = _weaponEquipmentFacade.getWeapon();
            Enemy enchantedWeapon = new WeaponToEnemyAdapter(weapon);
            return enchantedWeapon;
        }

        protected override string getLocationName() => _name;
    }
}
