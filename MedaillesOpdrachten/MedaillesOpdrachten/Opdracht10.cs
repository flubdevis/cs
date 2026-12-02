using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedaillesOpdrachten
{
    internal class Opdracht10
    {
        public void Start()
        {
            Console.WriteLine("Typ het woord dat je wilt omkeren:");
            string woord = Console.ReadLine();
            string omgekeerd = reverse(woord);
            if (string.Equals(woord, omgekeerd, StringComparison.CurrentCultureIgnoreCase))
            {
                Console.WriteLine(woord + " omgekeerd is: " + woord);
                Console.WriteLine("Dat is een palindroom!");
            } else
            {
                Console.WriteLine(woord + " omgekeerd is: " + omgekeerd);
            }
        }

        public string reverse(string woord)
        {
            char[] array = woord.ToCharArray();
            Array.Reverse(array);
            return new string(array);
        }
    }
}
