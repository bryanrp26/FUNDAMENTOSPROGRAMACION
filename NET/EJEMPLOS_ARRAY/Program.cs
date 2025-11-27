class EjemplosArray
{
    public static void Main()
    {
        int[] numerosRellenos = { 1, 2, 3, 4, 5 };
        
        Console.WriteLine(numerosRellenos[0]); // Acceder al primer elemento del array
        numerosRellenos[3] = 10; // Modificar el cuarto elemento del array
        Console.WriteLine(numerosRellenos[0]);
        /*Bucle For para leer todos los datos del array*/
        int i; //Declaracion de variable de control
        for (i=0; i<numerosRellenos.Length; i++)
        {
            Console.WriteLine(numerosRellenos[i]);
        }
    }


}
