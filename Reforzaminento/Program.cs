using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Biblioteca;

namespace Reforzaminento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Triangulo t = new Triangulo();
            Cuadrado c = new Cuadrado();
            int opc1,opc2;
            string conti;


            do
            {
                menu1();
                do
                {
                    Console.Write("Ingrese una opcon: ");
                    opc1 = int.Parse(Console.ReadLine());
                    if (opc1 < 0 | opc1 > 4)
                        Console.WriteLine("Error. Ingrese nuevamente la opcion correcta");
                    else break;
                } while (true);

                switch(opc1)
                {
                    case 0:return;
                    case 1:

                        opc2 = menu2();
                        switch (opc2)
                        {
                            case 1:t.area(); break;
                            case 2:t.perimetro(); break;
                            default: Console.WriteLine("Opcion no valida."); break;
                        }
                        break;
                    
                    case 2:
                        opc2 = menu2();

                        Console.Write("\nIngrese lado: ");
                        int l = int.Parse(Console.ReadLine());
                        switch (opc2)
                        {
                            case 1:c.area(l); break;
                            case 2:c.perimetro(l); break;
                            default: Console.WriteLine("Opcion no valida."); break;
                        }
                        break; break;
                    case 3:
                        opc2 = menu2();
                        switch (opc2)
                        {
                            case 1: break;
                            case 2: break;
                            default: Console.WriteLine("Opcion no valida."); break;
                        }
                        break; break;
                    case 4:
                        opc2 = menu2();
                        switch (opc2)
                        {
                            case 1: break;
                            case 2: break;
                            default: Console.WriteLine("Opcion no valida."); break;
                        }
                        break; break;
                }
                do
                {
                    Console.Write("¿Desea continuar? (s/n): ");
                    conti= Console.ReadLine();
                    if (conti != "s" & conti != "n")
                        Console.WriteLine("Error. Ingrese nuevamente `s´ o `n´.\n");
                    else break;
                } while (true);
            } while ();
        }

        static void menu1()
        {
            Console.WriteLine("BIENVENIDOS AL CALCULOS DE AREAS Y PERIMETROS\n");
            Console.WriteLine("************Menu de opciones*******************");
            Console.WriteLine("*          1-.Triangulo                       *");
            Console.WriteLine("*          2-.Cuadrado                        *");
            Console.WriteLine("*          3-.Rectangulo                      *");
            Console.WriteLine("*          4-.Trapecio                        *");
            Console.WriteLine("***********************************************\n");
        }

        static int menu2()
        {
            Console.WriteLine("\n*** Seleccione calculo  ***");
            Console.WriteLine("*    1-.Area         *");
            Console.WriteLine("*    1-.Perimetro    *");
            Console.WriteLine("*******************************");

            Console.Write("Ingrese opcion: ");
            int opc = int.Parse(Console.ReadLine());
            return opc;
        }
    }
}
