using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Lab3
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("----------ТЕСТОВЫЙ ПРОГОН ЦЕПОЧКИ ОБЯЗАННОСТЕЙ----------");
            int incomingDamage = 100;
            double debuff = 1.5;
            bool hasInvulnerability = true;
            int barrierHealth = 100;
            Console.WriteLine(
                $"Тестовые данные:\n входящий урон [{incomingDamage}];\n множитель [{debuff}];" +
                $"\n неуязвим [{hasInvulnerability}];\n ед. здоровья у щита [{barrierHealth}]");

            DamageHandler chainStart = new BuffDebuffDamageHandler(debuff);
            DamageHandler chainFinish = chainStart;

            if (hasInvulnerability)
            {
                chainFinish = chainFinish.setNext(new InvulnerabilityDamageHandler());
            }

            if (barrierHealth > 0)
            {
                chainFinish = chainFinish.setNext(new BarrierDamageHandler(barrierHealth));
            }

            incomingDamage = chainStart.handle(incomingDamage);
            GameLogger.getInstance().log($"Итоговый урон: {incomingDamage}");
            Console.WriteLine("----------------ТЕСТОВЫЙ ПРОГОН ЗАВЕРШЕН----------------");
            Console.WriteLine("--------------------------------------------------------");

            GameEventPublisher gameEventPublisher = new GameEventPublisher();

            GameEventListener consoleListener = new GameConsoleEventListener();
            gameEventPublisher.Subscribe(GameEvent.GAME_START, consoleListener);
            gameEventPublisher.Subscribe(GameEvent.GAME_OVER, consoleListener);
            gameEventPublisher.Subscribe(GameEvent.GAME_VICTORY, consoleListener);

            PlayerProfileRepository repository = new PlayerProfileCacheRepository();

            GameEventListener updaterListener = new GameUpdaterEventListener(repository);
            gameEventPublisher.Subscribe(GameEvent.GAME_OVER, updaterListener);

            Console.WriteLine("Создайте своего персонажа:");
            Console.WriteLine("Введите имя:");
            string name = Console.ReadLine();

            PlayerProfile playerProfile = repository.getProfile(name);
            Console.WriteLine(
                    "Текущий счет игрока {0}: {1}",
                    playerProfile.getName(),
                    playerProfile.getScore());

            Console.WriteLine("Выберите класс из списка: " + string.Join(", ", Enum.GetNames(typeof(CharacterClass))));
            CharacterClass characterClass = (CharacterClass)Enum.Parse(typeof(CharacterClass), Console.ReadLine());

            EquipmentChest startingEquipmentChest = getChest(characterClass);
            Armor startingArmor = startingEquipmentChest.getArmor();
            Weapon startingWeapon = startingEquipmentChest.getWeapon();

            PlayableCharacter player =
                new PlayableCharacter.Builder()
                    .setName(name)
                    .setCharacterClass(characterClass)
                    .setArmor(startingArmor)
                    .setWeapon(startingWeapon)
                    .build();

            GameLogger gameLogger = GameLogger.getInstance();
            gameLogger.log($"{player.getName()} очнулся на распутье!");

            gameLogger.log($"К {player.getName()} присоединяется компаньон!!!");
            Companion companion = new Companion(characterClass);

            Console.WriteLine($"Куда вы двинетесь? Выберите локацию: {Forest._name}, {DragonBarrow._name}, {HauntedManor._name}");
            string locationName = Console.ReadLine();
            Location location = getLocation(locationName);

            Enemy enemy = location.enterLocation(player);

            bool strongEnemyCurse = new Random().Next(2) == 0;
            if (strongEnemyCurse)
            {
                gameLogger.log($"Боги особенно немилостивы к {player.getName()}, сегодня его ждет страшная битва...");
                enemy = addEnemyModifiers(enemy);
            }


            Random random = new Random();
            while (player.isAlive() && enemy.isAlive())
            {
                Console.WriteLine("Введите что-нибудь чтобы атаковать!");
                Console.ReadLine();
                player.attack(enemy);
                companion.attack(enemy);

                if (!enemy.isAlive()) break;

                bool stunned = random.Next(2) == 0;
                if (stunned)
                {
                    gameLogger.log($"{enemy.getName()} был оглушен атакой {player.getName()}!");
                    continue;
                }
                enemy.attack(player);
            }

            Console.WriteLine();

            if (!player.isAlive())
            {
                gameLogger.log($"{player.getName()} был убит...");

                gameEventPublisher.NotifyAll(GameEvent.GAME_OVER, playerProfile);

                playerProfile = repository.getProfile(name);
                Console.WriteLine(
                    "Новый счет игрока {0}: {1}",
                    playerProfile.getName(),
                    playerProfile.getScore());
                return;
            }

            gameLogger.log($"Злой {enemy.getName()} был побежден! " +
                $"{player.getName()} отправился дальше по тропе судьбы...");

            int score = getScore(locationName, strongEnemyCurse);
            repository.updateHighScore(name, score);
            playerProfile = repository.getProfile(name);
            Console.WriteLine(
                    "Новый счет игрока {0}: {1}",
                    playerProfile.getName(),
                    playerProfile.getScore());
        }



        private static Enemy addEnemyModifiers(Enemy enemy)
        {
            BaseEnemyDecorator decorator = new BaseEnemyDecorator(enemy);

            double secondModifierProbablity = 0.3;
            bool secondModiferProc = secondModifierProbablity <= new Random().NextDouble();
            if (new Random().Next(2) == 0)
            {
                decorator = new LegendaryEnemyDecorator(decorator);
                if (secondModiferProc)
                    decorator = new WindfuryEnemyDecorator(decorator);
            }
            else
            {
                decorator = new WindfuryEnemyDecorator(decorator);
                if (secondModiferProc)
                    decorator = new LegendaryEnemyDecorator(decorator);
            }

            return decorator;
        }

        private static EquipmentChest getChest(CharacterClass characterClass)
        {
            switch (characterClass)
            {
                case CharacterClass.MAGE:
                    return new MagicalEquipmentChest();
                case CharacterClass.WARRIOR:
                    return new WarriorEquipmentChest();
                case CharacterClass.THIEF:
                    return new ThiefEquipmentChest();
                default:
                    throw new ArgumentException();
            }
        }

        private static Location getLocation(string locationName)
        {
            switch (locationName.ToLower(CultureInfo.InvariantCulture))
            {
                case Forest._name:
                    return new Forest();
                case DragonBarrow._name:
                    return new DragonBarrow();
                case HauntedManor._name:
                    return new HauntedManor();
                default:
                    throw new ArgumentException();
            }
        }
        private static int getScore(string locationName, bool strongEnemy)
        {
            int baseScore = 0;
            switch (locationName.ToLower(CultureInfo.InvariantCulture))
            {
                case Forest._name:
                    baseScore = 10;
                    break;
                case HauntedManor._name:
                    baseScore = 50;
                    break;
                case DragonBarrow._name:
                    baseScore = 100;
                    break;
                default:
                    throw new ArgumentException();
            }

            if (strongEnemy) return baseScore * 2;
            return baseScore;
        }
    }
}
