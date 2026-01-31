using Legacy.Entities.Enemies;
using Legacy.Entities.Items;
using Legacy.Entities.Weapons;
using Legacy.LocationGens;

namespace Legacy.Locations.LocationGens
{
    public class SeekersCryptGen : Gen
    {

        protected override void GenerateWeapons()
        {
            for (int i = 0; i < 2; i++)
            {
                int result = Random.Shared.Next(0, 12);
                if (result > 6)
                    SpawnTierWeapon(1);
                else
                {
                    var spawn = FreeCells[Random.Shared.Next(FreeCells.Count)];
                    FreeCells.Remove(spawn);
                    Weapon weapon = new Fist();
                    switch (result)
                    {
                        case 0:
                            weapon = new CursedScythe();
                            break;
                        case 1:
                            weapon = new FallenHeroShield();
                            break;
                        case 2:
                            weapon = new HowlingFear();
                            break;
                        case 3:
                            weapon = new NecromancerHand();
                            break;
                        case 4:
                            weapon = new Sickles();
                            break;
                        case 5:
                            weapon = new SoulLantern();
                            break;
                        case 6:
                            weapon = new TwinFaith();
                            break;
                    }
                    weapon.Spawn(spawn);
                }

            }
        }
        protected override void GenerateEnemies()
        {
            if (Core.Game.Location.Level == Core.Game.Location.MaxLevel / 2 + 1)
                SpawnEliteEnemy();
            Enemy enemy = new Mimic();
            for (int i = 0; i < GameSession.MapHeight; i++)
            {
                var spawn = FreeCells[Random.Shared.Next(FreeCells.Count)];
                FreeCells.Remove(spawn);
                switch (Random.Shared.Next(0, 126))
                {
                    case <= 75:
                        int result = Random.Shared.Next(0, 3);
                        if (result == 0 && Core.Game.Location.Level >= 3)
                            enemy = new CoffinWorm();
                        else if (result == 1 && Core.Game.Location.Level >= 2)
                            enemy = new DeathSeeker();
                        else
                            enemy = new Skeleton();
                        break;
                    case <= 100:
                        enemy = new Ghoul();
                        break;
                    case <= 125:
                        enemy = new FleshGolem();
                        break;
                }
                enemy.Spawn(spawn);


            }



        }

        protected override void GeneratePattern()
        {
            if(Core.Game.Location.Level == Core.Game.Location.MaxLevel)
                SpawnBoss();
            else
            {
                switch (Random.Shared.Next(0, 2))
                {
                    case 0:
                        SeekersCryptPatterns.Necropolis();
                        break;
                    case 1:
                        SeekersCryptPatterns.Graveyard();
                        break;
                }
            }


        }

        protected override void SpawnBoss()
        {
            SeekersCryptPatterns.NecromancerBossRoom();
            SeekersCryptPatterns.TombHalls();
            var spawn = (GameSession.MapWidth / 2, GameSession.MapHeight / 2);
            if (FreeCells.Contains(spawn))
                FreeCells.Remove(spawn);
            ArchNecromancer arch = new ArchNecromancer();
            arch.Spawn(spawn);
        }
    }
}
