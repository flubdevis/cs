using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MedaillesOpdrachten
{
    internal class Opdracht8
    {
        public void Start()
        {
            Weapon player1 = new Weapon("Player1", 5, 5);
            Weapon player2 = new Weapon("Player2", 7, 4);
            Weapon player3 = new Weapon("Player3", 3, 6);

            List<Weapon> characters = new List<Weapon>
            {
                player1,
                player2,
                player3
            };

            for (int i = 0; i < characters.Capacity-1; i++)
            {
                characters[i].ShowStats();
            }
        }
       
        public class Weapon
        {
            string Name;
            int Level;
            int Lives;


            public Weapon(string name, int level, int lives)
            {   
                Name = name;
                Level = level;
                Lives = lives;
            }
            
            public void ShowStats()
            {

                Console.WriteLine("Name: "+Name+"\nLevel: "+Level+"\nLives: "+Lives+"\n");

            }
        }
    }
}
