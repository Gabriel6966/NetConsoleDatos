using NetConsoleDatos;

Console.WriteLine("Acceso a datos");
/*Data01FirstConnection data = new Data01FirstConnection();
data.Conectar();
data.LeerDatos();
data.Desconectar();*/

Data02Parametros data02 = new Data02Parametros();
data02.Conectar();
data02.BuscarEmpleados();
data02.Desconectar();



Console.WriteLine("Fin del programa");
Console.ReadKey();
