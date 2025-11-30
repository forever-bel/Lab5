using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public interface PlayerProfileRepository
    {
        PlayerProfile getProfile(string name);
        void updateHighScore(string name, int score);
    }
}
