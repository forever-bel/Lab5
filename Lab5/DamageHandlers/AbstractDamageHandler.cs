using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab3
{
    public class AbstractDamageHandler : DamageHandler
    {
        private DamageHandler _nextHandler;

        public DamageHandler setNext(DamageHandler nextHandler)
        {
            _nextHandler = nextHandler;
            return nextHandler;
        }

        public virtual int handle(int incomingDamage)
        {
            if (_nextHandler == null) return incomingDamage;
            return _nextHandler.handle(incomingDamage);
        }
    }
}
