using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class PlayerProfileCacheRepository : PlayerProfileRepository
    {
        private readonly Dictionary<string, PlayerProfile> _cachedProfiles;
        private readonly PlayerProfileDBRepository _database;

        public PlayerProfileCacheRepository()
        {
            _cachedProfiles = new Dictionary<string, PlayerProfile>();
            _database = new PlayerProfileDBRepository();
        }

        public PlayerProfile getProfile(string name)
        {
            if (!_cachedProfiles.ContainsKey(name))
            {
                Console.WriteLine("Профиль игрока не найден в кеше...");
                PlayerProfile playerProfileFromDatabase = _database.getProfile(name);
                _cachedProfiles[name] = playerProfileFromDatabase;
            }

            Console.WriteLine("Профиль игрока достается из кеша...");
            return _cachedProfiles[name];
        }

        public void updateHighScore(string name, int score)
        {
            if (!_cachedProfiles.ContainsKey(name))
            {
                Console.WriteLine("Профиль игрока не найден в кеше...");
                _database.updateHighScore(name, score);
                PlayerProfile playerProfileFromDatabase = _database.getProfile(name);
                _cachedProfiles[name] = playerProfileFromDatabase;
                return;
            }

            PlayerProfile cachedProfile = _cachedProfiles[name];
            cachedProfile.setScore(Math.Max(score, cachedProfile.getScore()));
            _database.updateHighScore(name, score);
        }
    }
}
