using System;

class Program
{
    static double Sumar(double a, double b)
    {
        return a + b;
    }

    static double Restar(double a, double b)
    {
        return a - b;
    }

    static double Multiplicar(double a, double b)
    {
        return a * b;
    }

    static double Dividir(double a, double b)
    {
        return a / b;
    }

    static void Main()
    {
        int opcion;

        do
        {
            Console.WriteLine("=== CALCULADORA MODULAR ===");
            Console.WriteLine("1. Sumar");
            Console.WriteLine("2. Restar");
            Console.WriteLine("3. Multiplicar");
            Console.WriteLine("4. Dividir");
            Console.WriteLine("5. Salir");
            Console.Write("Elige una opción: ");

            opcion = Convert.ToInt32(Console.ReadLine());

            if (opcion >= 1 && opcion <= 4)
            {
                Console.Write("Ingresa el primer número: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Ingresa el segundo número: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Resultado: " + Sumar(num1, num2));
                        break;

                    case 2:
                        Console.WriteLine("Resultado: " + Restar(num1, num2));
                        break;

                    case 3:
                        Console.WriteLine("Resultado: " + Multiplicar(num1, num2));
                        break;

                    case 4:
                        if (num2 != 0)
                        {
                            Console.WriteLine("Resultado: " + Dividir(num1, num2));
                        }
                        else
                        {
                            Console.WriteLine("Error: No se puede dividir entre cero.");
                        }
                        break;
                }
            }
            else if (opcion != 5)
            {
                Console.WriteLine("Opción inválida.");
            }

            Console.WriteLine();

        } while (opcion != 5);

        Console.WriteLine("Programa finalizado.");
    }
}   
