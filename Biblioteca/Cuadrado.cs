using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Biblioteca
{
    public class Cuadrado
    {
        public void area(int l)
        {
            Console.WriteLine("\nArea: " + (l * l));
        }

        public void perimetro (int l)
        {
            Console.WriteLine("\nPerimeto: " + (4 * l));
        }
          
    }
}
