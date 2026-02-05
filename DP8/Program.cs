using System;

namespace GameMissionProject
{

    public class MapLoader
    {
        public void LoadMapFile(string mapName)
        {
            Console.WriteLine($"[MapLoader] Načítám soubor mapy: '{mapName}.map' z disku...");
            Console.WriteLine("[MapLoader] Mapa úspěšně načtena do paměti.");
        }
    }

    public class CharacterManager
    {
        public void InitializeActors(int playerCount, bool spawnEnemies)
        {
            Console.WriteLine($"[CharacterManager] Inicializuji {playerCount} hráče...");
            if (spawnEnemies)
            {
                Console.WriteLine("[CharacterManager] Spawnování nepřátel na startovní pozice...");
            }
            Console.WriteLine("[CharacterManager] Postavy připraveny.");
        }
    }

    public class InventorySystem
    {
        public bool CheckDatabaseConnection()
        {
            Console.WriteLine("[InventorySystem] Ověřuji databázi předmětů...");
            return true;
        }

        public void LoadDefaultLoadout()
        {
            Console.WriteLine("[InventorySystem] Načítám základní vybavení hráče.");
        }
    }

    public class AudioEngine
    {
        public void BootUpSystem()
        {
            Console.WriteLine("[AudioEngine] Zvukový engine startuje...");
        }

        public void SetMasterVolume(float level)
        {
            Console.WriteLine($"[AudioEngine] Hlasitost nastavena na {level}%.");
        }

        public void TriggerAmbientSound()
        {
            Console.WriteLine("[AudioEngine] Přehrávám zvuky prostředí.");
        }
    }

    public class HUDController
    {
        public void DrawLayout()
        {
            Console.WriteLine("[HUDController] Vykresluji ukazatele zdraví a munice.");
        }
    }
    public class GameMissionFacade
    {
        public MapLoader Map { get; private set; }
        public CharacterManager Characters { get; private set; }
        public InventorySystem Inventory { get; private set; }
        public AudioEngine Audio { get; private set; }
        public HUDController HUD { get; private set; }

        public GameMissionFacade()
        {
            Map = new MapLoader();
            Characters = new CharacterManager();
            Inventory = new InventorySystem();
            Audio = new AudioEngine();
            HUD = new HUDController();
        }

        public void StartMission(string missionName)
        {
            Console.WriteLine("\n--- POŽADAVEK: SPUSTIT HERNÍ MISI ---");
            Console.WriteLine("Facade začíná orchestraci subsystémů...\n");

            Map.LoadMapFile(missionName);

            Characters.InitializeActors(1, true);

            if (Inventory.CheckDatabaseConnection())
            {
                Inventory.LoadDefaultLoadout();
            }
            else
            {
                Console.WriteLine("CHYBA: Inventář nelze načíst!");
                return;
            }

            Audio.BootUpSystem();
            Audio.SetMasterVolume(80.0f);
            Audio.TriggerAmbientSound();

            HUD.DrawLayout();
            HUD.DrawLayout();

            Console.WriteLine("\n--- MISE ÚSPĚŠNĚ SPUŠTĚNA ---\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            GameMissionFacade gameEngine = new GameMissionFacade();
            gameEngine.StartMission("Temný_Les_Level_1");

            
            Console.WriteLine("--- TESTOVÁNÍ POUZE ZVUKU (POKROČILÝ UŽIVATEL) ---");
            gameEngine.Audio.BootUpSystem();
            gameEngine.Audio.SetMasterVolume(100f);
            
            HUDController standaloneHud = new HUDController();
            standaloneHud.DrawLayout();

            Console.ReadKey();
        }
    }
}