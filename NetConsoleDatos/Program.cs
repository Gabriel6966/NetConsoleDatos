using NetConsoleDatos;

Console.WriteLine("Acceso a datos");
/*Data01FirstConnection data = new Data01FirstConnection();
data.Conectar();
data.LeerDatos();
data.Desconectar();*/

Data03DeleteEnfermo data03 = new Data03DeleteEnfermo();

//Mostramos los enfermos antes de eliminar uno
await data03.LeerEnfermosAsync();
Console.WriteLine("Introduce el numero de inscripcion del enfermo a eliminar");
int inscripcion = Convert.ToInt32(Console.ReadLine());
await data03.DeleteEnfermoAsync(inscripcion);



/*Data02Parametros data02 = new Data02Parametros();
data02.Conectar();
Console.WriteLine("Introduce el numero de departamento");
int deptNo = Convert.ToInt32(Console.ReadLine());

await data02.BuscarEmpleadoAsync(deptNo);
data02.Desconectar();
*/


Console.WriteLine("Fin del programa");
Console.ReadKey();
