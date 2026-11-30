using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MedaillesOpdrachten.Opdracht8;

namespace MedaillesOpdrachten
{
    internal class Opdracht9
    {
        public void Start()
        {
            Weapon GoudePrikker = new Weapon("Goude Prikker", 10,"Melee");

            Weapon Glock = new Weapon("Glock", 75,"Ranged");

            Weapon Speer = new Weapon("Goude Prikker", 17,"Melee");

            GoudePrikker.UpgradeItem(10);

            Glock.UpgradeItem(25);

            Speer.UpgradeItem(13);

            List<Weapon> weapons = new List<Weapon>
            {
                GoudePrikker,
                Glock,
                Speer
            };

            for (int i = 0; i < weapons.Capacity - 1; i++)
            {
                weapons[i].ShowStats();
            }
        }

        public class Weapon
        {
            int Damage;
            string Name;
            string Type;
            public Weapon(String Name, int Damage, string Type)
            {
                this.Damage = Damage;
                this.Name = Name;
                this.Type = Type;
            }

            public void ShowStats()
            {
                Console.WriteLine(Type+" | "+Name+" doet "+Damage+" damage.");
            }

            public void UpgradeItem(int DamageToAdd)
            {
                Damage += DamageToAdd;
            }
        }
    }
}
