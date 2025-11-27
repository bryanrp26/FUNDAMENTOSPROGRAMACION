using System;

class OperacionesAritmeticas
{
    // Método de suma
    public static int Sumar(int a, int b)
    {
        return a + b;
    }

    // Método de resta
    public static int Restar(int a, int b)
    {
        return a - b;
    }

    // Método de multiplicación
    public static int Multiplicar(int a, int b)
    {
        return a * b;
    }

    // Método de división
    public static double Dividir(int a, int b)
    {
        if (b == 0)
        {
            Console.WriteLine("Error: división por cero.");
            return double.NaN; // Retorna "No es un número"
        }
        return (double)a / b; // Conversión a double para obtener resultado decimal
    }

    // Método de módulo (resto de la división)
    public static int Resto(int a, int b)
    {
        if (b == 0)
        {
            Console.WriteLine("Error: resto por cero.");
            return 0;
        }
        return a % b;
    }
    // Método de porcentaje de a con respecto a b
    public static int Porcentaje (int a, int b)
    {
        return a * b / 100;
    }
    // Método que devuelve el número mayor
    public static int Masvalor(int a, int b)
    {
        if (a >= b)
        {

            Console.WriteLine("El 1er numero es mayor o igual que el 2do");
            return a;
        }
        else
        {
            Console.WriteLine("El 2do numero es mayor que el 1er");
            return b;
        }
    }

    //Método que devuelve el valor aumentado de a respecto a b
    public static int Aumentar(int a, int b)

    {
        return a += b;
    }

    // Método comparar valores iguales
    public static bool Comparar(int a, int b)
    {
        if (a == b)
        {
            return true;
            Console.WriteLine("Los numeros son iguales");
            
        }
        else
        {
            return false;
            Console.WriteLine("Los numeros son diferentes/no igulaes");
        }  
            
        
    }
    public static void Main()
    {
        Console.WriteLine("Dame dos numeros para relizar operaciones aritmeticas:");
        Console.WriteLine("El primer numero");
        string entrada1 = Console.ReadLine();
        int num1 = int.Parse(entrada1);//Conversión de string a int

        Console.WriteLine("El segundo numero");
        string entrada2 = Console.ReadLine();
        int num2 = int.Parse(entrada2);//Conversión de string a int


        Console.WriteLine($"Suma: {Sumar(num1, num2)}");
        Console.WriteLine($"Resta: {Restar(num1, num2)}");
        Console.WriteLine($"Multiplicación: {Multiplicar(num1, num2)}");
        Console.WriteLine($"División: {Dividir(num1, num2)}");
        Console.WriteLine($"Resto: {Resto(num1, num2)}");
        Console.WriteLine($"Porcentaje: {Porcentaje(num1, num2)}");
        Console.WriteLine($"El numero mayor es: {Masvalor(num1, num2)}");
        Console.WriteLine($"El valor aumentado del primer numero es: {Aumentar(num1, num2)}");
        Console.WriteLine($"¿Los dos numeros son iguales? {Comparar(num1, num2)}");
    }
}
