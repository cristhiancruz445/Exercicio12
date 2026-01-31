using System.Globalization;
namespace Exercicio12
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Digite um número: ");
            
            double numero = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);
            
            if (numero < 0.00 || numero > 100.00)
            {
                Console.WriteLine("Fora de Intervalo");
            }
            else if (numero <= 25.00)
            {
                Console.WriteLine("Intervalo [0,25]");
            }
            else if (numero <= 50.00)
            {
                Console.WriteLine("Intervalo [25,50]");
            }
            else if (numero <= 75.00)
            {
                Console.WriteLine("Intervalo [50,75]");
            }
            else
            {
                Console.WriteLine("Intervalo [75,100]");
            }
        }
    }
}