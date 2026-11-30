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
            Character player1 = new Character("Player1", 5, 5);
            Character player2 = new Character("Player2", 7, 4);
            Character player3 = new Character("Player3", 3, 6);

            List<Character> characters = new List<Character>();
            characters.Add(player1);
            characters.Add(player2);
            characters.Add(player3);

            for (int i = 0; i < characters.Capacity-1; i++)
            {
                characters[i].ShowStats();
            }
        }
       
        public class Character
        {
            string Name;
            int Level;
            int Lives;


            public Character(string name, int level, int lives)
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
