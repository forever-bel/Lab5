using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    [Serializable]
    public class PlayerProfile
    {
        private static long serialVersionUID = 1540076508561334783L;

        private string _name;
        private int _score;

        public PlayerProfile(string name, int score)
        {
            _name = name;
            _score = score;
        }

        public String getName() => _name;
        public void setName(string name) => _name = name;
        public int getScore() => _score;
        public void setScore(int score) => _score = score;
    }
}
