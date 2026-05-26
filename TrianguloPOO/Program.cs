using System.Globalization;

namespace TrianguloPOO;

class Program
{
    static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        string finishProgram = "";
        while (finishProgram == "")
        {
            Triangle x, y;

            x = new Triangle();
            y = new Triangle();

            Console.WriteLine("Entre Com as Medidas do Triângulo X:");

            x.A = double.Parse(Console.ReadLine());
            x.B = double.Parse(Console.ReadLine());
            x.C = double.Parse(Console.ReadLine());

            Console.WriteLine("Entre Com as Medidas do Triângulo Y:");

            y.A = double.Parse(Console.ReadLine());
            y.B = double.Parse(Console.ReadLine());
            y.C = double.Parse(Console.ReadLine());

            double areaX = x.Area();
            double areaY = y.Area();

            Console.WriteLine();


            if ((double.IsNaN(areaX) || areaX == 0) && (double.IsNaN(areaY) || areaY == 0))
            {
                Console.WriteLine("É Impossível Fazer o Cálculo de Ambos os Triângulos");
            }

            else if (double.IsNaN(areaX) || areaX == 0)
            {
                Console.WriteLine("É Impossível Fazer o Cálculo do Triângulo X");
                Console.WriteLine($"Área do Triângulo Y: {areaY:0.####}");
            }

            else if (double.IsNaN(areaY) || areaY == 0)
            {
                Console.WriteLine($"Área do Triângulo X: {areaX:0.####}");
                Console.WriteLine("É Impossível Fazer o Cálculo do Triângulo Y");
            }

            else
            {
                Console.WriteLine($"Área do Triângulo X: {areaX:0.####}");
                Console.WriteLine($"Área do Triângulo Y: {areaY:0.####}");

                Console.WriteLine();

                if (areaX > areaY)
                {
                    Console.WriteLine("(O Triângulo X Tem a Maior Área)");
                }
                else if (areaX < areaY)
                {
                    Console.WriteLine("(O Triângulo Y Tem a Maior Área)");
                }

                else
                {
                    Console.WriteLine("(Os Triângulos Tem a Mesma Área)");
                }
            }

            Console.WriteLine();

            Console.WriteLine("Aperte ENTER Para Começar Um Novo Cálculo");
            Console.WriteLine("OU");
            Console.WriteLine("Digite Qualquer Outra Coisa Para Finalizar o Programa");

            finishProgram = Console.ReadLine();
        }

        Console.WriteLine();
        Console.WriteLine("PROGRAMA FINALIZADO");
    }
}