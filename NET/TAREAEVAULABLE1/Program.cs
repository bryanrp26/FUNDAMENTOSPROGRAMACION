using System;

class Calculadora{
//metodo para sumar dos numeros

    public static int Sumar(int a, int b)
    {
        return a + b;
    }

//metodo para restar dos numeros
    public static int Restar(int a, int b)
    {
        return a - b;
    }

//metodo para multiplicar dos numeros
    public static int Multiplicar(int a, int b)
    {
        return a * b;
    }

//metodo para dividir dos numeros
    public static double Dividir(int a, int b)
    {
        return (double) a / b;    
    }

// Ejecución de la calculadora

public static void Main()
{
            int numero1, numero2;
    do {
            
            Console.WriteLine("Introduce el 1er numero positivo: ");
            numero1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Introduce el 2do numero positivo: ");
            numero2 = int.Parse(Console.ReadLine());

            if (numero1 < 0 || numero2 < 0)
            {
                Console.WriteLine("Error: Ambos números deben ser positivos. Inténtelo de nuevo.");
            }
            
        } while (numero1 < 0 || numero2 < 0);

   // Mostramos el menu
    int opcion;
    do{
    Console.Write("\n");
    Console.WriteLine("\nSeleccione la operación que desea realizar:");
    Console.Write("\n MENU");
    Console.Write("\n \n");
    Console.WriteLine("1. Sumar");
    Console.WriteLine("2. Restar");
    Console.WriteLine("3. Multiplicar");
    Console.WriteLine("4. Dividir");
    Console.WriteLine("5. Ingresar nuevos numeros");
    Console.WriteLine("6. Salir");
    Console.Write("\n");
        opcion = int.Parse(Console.ReadLine());

     //Realizamos la operación según la opción seleccionada
    switch (opcion)
            {
                case 1:
                    Console.WriteLine($"\nEl resultado de la suma es: {numero1} + {numero2} = " + Sumar(numero1, numero2));
                    break;
                case 2:
                    Console.WriteLine($"\nEl resultado de la resta es: {numero1} - {numero2} = " + Restar(numero1, numero2));
                    break;
                case 3:
                    Console.WriteLine($"\nEl resultado de la multiplicación es: {numero1} * {numero2} = " + Multiplicar(numero1, numero2));
                    break;
                case 4:
                    if (numero2 == 0)
                    {
                        Console.WriteLine("\nError: No se puede dividir entre cero.");
                    }
                    else
                    {
                        //División con formato de 2 decimales
                        Console.WriteLine($"\nEl resultado de la división es: {numero1} / {numero2} = {Dividir(numero1, numero2):F2}");
                    }
                    break;
                case 5:
                    do {

                        Console.WriteLine("\nIntroduce el 1er numero positivo: ");
                        numero1 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Introduce el 2do numero positivo: ");
                        numero2 = int.Parse(Console.ReadLine());

                        if (numero1 < 0 || numero2 < 0)
                        {
                            Console.WriteLine("Error: Ambos números deben ser positivos. Inténtelo de nuevo.");
                        }
                    } while (numero1 < 0 || numero2 < 0);
                    break;
                case 6:
                        Console.WriteLine("\nSaliendo del programa.");
                    break;
                default:
                        Console.WriteLine("\nOpcion no válida. Por favor, seleccione una opcion del 1 al 6.");
                    break;
            }  
    }while (opcion != 6);
Console.WriteLine("\nFin del programa");

}
}
