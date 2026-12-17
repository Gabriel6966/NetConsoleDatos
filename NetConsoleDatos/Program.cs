using NetConsoleDatos;

Console.WriteLine("Acceso a datos");
Data01FirstConnection data = new Data01FirstConnection();
data.Conectar();
data.Desconectar();
Console.ReadLine();
Console.ReadKey();
