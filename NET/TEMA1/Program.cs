// See https://aka.ms/new-console-template for more information
Console.WriteLine("BUENAS, NECESITO ALGUNOS DATOS TUYOS!");
Console.WriteLine("TU NOMBRE");
String? nombre = Console.ReadLine();
Console.WriteLine("TU APELLIDO");
String apellido = Console.ReadLine();
Console.WriteLine("TU CORREO");
String correo = Console.ReadLine();
Console.WriteLine("TU DIRECCION");
String direccion = Console.ReadLine();

Console.WriteLine($"Felicidades {nombre}, te llegará un correo a tu cuenta {correo} con todos los datos que has introducido");

