using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class PlayerProfileDBRepository : PlayerProfileRepository
    {
        private static readonly string SCORE_FILENAME = "score.txt";
        private readonly string scoreDb = SCORE_FILENAME;

        public PlayerProfileDBRepository()
        {
            try
            {
                if (File.Exists(SCORE_FILENAME)) return;

                using (File.Create(SCORE_FILENAME)) { }

                Dictionary<string, PlayerProfile> emptyDb = new Dictionary<string, PlayerProfile>();
                update(emptyDb);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to initialize database", ex);
            }
        }

        public PlayerProfile getProfile(string name)
        {
            Console.WriteLine("Из базы данных достается информация о профилях игроков..");
            Dictionary<string, PlayerProfile> playerProfileMap = FindAll();
            if (!playerProfileMap.ContainsKey(name))
            {
                Console.WriteLine("В базе данных создается новый профиль...");
                playerProfileMap[name] = new PlayerProfile(name, 0);
            }
            update(playerProfileMap);
            return playerProfileMap[name];
        }

        public void updateHighScore(string name, int score)
        {
            Console.WriteLine("В базе данных обновляются очки игрока...");
            Dictionary<string, PlayerProfile> playerProfileMap = FindAll();
            if (!playerProfileMap.ContainsKey(name))
            {
                Console.WriteLine("В базе данных создается новый профиль...");
                playerProfileMap[name] = new PlayerProfile(name, 0);
            }
            playerProfileMap[name].setScore(Math.Max(score, playerProfileMap[name].getScore()));
            update(playerProfileMap);
        }

        private Dictionary<string, PlayerProfile> FindAll()
        {
            try
            {
                using (FileStream fs = new FileStream(scoreDb, FileMode.Open))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    Dictionary<string, PlayerProfile> scores = (Dictionary<string, PlayerProfile>)formatter.Deserialize(fs);
                    return scores;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to read from database", ex);
            }
        }

        private void update(Dictionary<string, PlayerProfile> scores)
        {
            try
            {
                using (FileStream fs = new FileStream(scoreDb, FileMode.Create))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(fs, scores);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update database", ex);
            }
        }
    }
}
