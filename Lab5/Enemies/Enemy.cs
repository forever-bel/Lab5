using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public abstract class Enemy
    {
        protected string _name;
        protected int _health;
        protected int _damage;

        public virtual string getName() => _name;
        public virtual int getHealth() => _health;

        public abstract void takeDamage(int damage);

        public abstract void attack(PlayableCharacter player);

        public virtual bool isAlive()
        {
            return _health > 0;
        }
    }
}
