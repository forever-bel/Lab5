using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class GameUpdaterEventListener : GameEventListener
    {
        private PlayerProfileRepository _playerProfileRepository;

        public GameUpdaterEventListener(PlayerProfileRepository playerProfileRepository)
        {
            _playerProfileRepository = playerProfileRepository;
        }
        
        public void update(GameEvent @event, PlayerProfile playerProfile)
        {
            if (@event == GameEvent.GAME_OVER)
            _playerProfileRepository.updateHighScore(playerProfile.getName(), 0);
        }
    }
}
