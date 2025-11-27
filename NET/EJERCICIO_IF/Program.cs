class EjercicioIf
{
    public static int NumeroPar()
    {
        Console.WriteLine("Ingrese un número: ");
        string numero = Console.ReadLine();
        
        int NumeroConvertido = int.Parse(numero);
        if (NumeroConvertido < 0)
        {
            Console.WriteLine("Valor numérico incorrecto, no se aplica ninguna lógica.");
            return NumeroConvertido;
        }
         else if (NumeroConvertido == 0)
        {
            Console.WriteLine("Valor incorrecto.");
            return NumeroConvertido;   

        } else if (NumeroConvertido % 2 == 0)
        {
            Console.WriteLine("El número a evaluar es par.");
            return NumeroConvertido;
        }
    
        else 
        {
            Console.WriteLine("El número a evaluar es impar.");
            return NumeroConvertido;
        }
    }

    public static void Main()
    {
        NumeroPar();
    }

}


