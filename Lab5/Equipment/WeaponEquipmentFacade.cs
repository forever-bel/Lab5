using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Lab3
{
    public class WeaponEquipmentFacade
    {
        private EquipmentChest _equipmentChest;

        public WeaponEquipmentFacade(CharacterClass characterClass)
        {
            switch (characterClass)
            {
                case CharacterClass.MAGE:
                    _equipmentChest = new MagicalEquipmentChest();
                    break;
                case CharacterClass.WARRIOR:
                    _equipmentChest = new WarriorEquipmentChest();
                    break;
                case CharacterClass.THIEF:
                    _equipmentChest = new ThiefEquipmentChest();
                    break;
                default:
                    throw new ArgumentException();
            }
        }

        public Weapon getWeapon() => _equipmentChest.getWeapon();
    }
}
