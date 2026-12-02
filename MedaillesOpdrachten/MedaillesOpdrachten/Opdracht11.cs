using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace MedaillesOpdrachten
{
    internal class Opdracht11
    {
        int score = 0;
        int questionnr = 1;
        Random rnd = new Random();
        public void Start()
        {
            Question();
        }

        public void Question()
        {
            if (questionnr <= 5)
            {
                double PlayerAnswr;
                Console.WriteLine("vraag " + questionnr+"/5");
                Som som1 = new Som(RandomNumber(), RandomNumber(), RandomType());
                som1.showQuestion();
                Console.WriteLine("Typ je antwoord hier:");
                string PlayerAnswer = Console.ReadLine();
                if (Double.TryParse(PlayerAnswer, out PlayerAnswr))
                {
                    if (PlayerAnswr == som1.CheckAnswer())
                    {
                        Console.WriteLine("Dat was goed!\n");
                        score++;
                        questionnr++;
                        Console.Clear();
                        Question();
                    }
                    else
                    {
                        Console.WriteLine("Fout!, het antwoord was: " + som1.CheckAnswer()+"\n");
                        questionnr++;
                        Console.Clear();
                        Question();
                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("vul alleen een getal in!\n");
                    Question();
                }
            }
            else if (questionnr >= 5) 
            {
                Console.Clear();
                Console.WriteLine("Je score was: "+score+"\n");
                if (score >= 5)
                {
                    Console.WriteLine("Je had alles goed! Ga zo door!\n");
                }
                else if (score < 5 && score > 2)
                {
                    Console.WriteLine("Goed gedaan!\n");
                }
                else
                {
                    Console.WriteLine("Tja.. volgende keer beter\n");
                }
            
            }
            Console.WriteLine("Wil je nog een keer spelen?");
            String input = Console.ReadLine();
            switch (input)
            {
                case "Y":
                    Console.Clear();
                    score = 0;
                    questionnr = 1;
                    Start();
                    break;
                case "N":
                    Console.Clear();
                    break;
                default:
                    Console.Clear();
                    break;
            }
        }
        public int RandomNumber()
        {
            return rnd.Next(1, 11);
        }
        public string RandomType()
        {   
            int rng = rnd.Next(1, 5);
            if(rng == 1)
            {
                return "*";
            } else if (rng == 2)
            {
                return "/";
            }
            else if (rng == 3)
            {
                return "+";
            }
            else if (rng == 4)
            {
                return "-";
            }
            else
            {
                return "";
            }
        }
        public class Som
        {
            double getal1;
            double getal2;
            string type;
            double answer;
            public Som(int getal1, int getal2, string type)
            {
                this.getal1 = getal1;
                this.getal2 = getal2;
                this.type = type;
            }

            public void showQuestion()
            {
                Console.WriteLine("\n"+getal1 + " " + type + " " + getal2);
            }
            public double CheckAnswer()
            {
                if (type == "*")
                {
                    return answer = getal1 * getal2;
                }
                else if (type == "/")
                {
                    return answer = getal1 / getal2;
                }
                else if (type == "+")
                {
                    return answer = getal1 + getal2;
                }
                else if (type == "-")
                {
                    return answer = getal1 - getal2;
                }
                else 
                {
                    return answer = 0; //idk
                }
            }
        }
    }
}
