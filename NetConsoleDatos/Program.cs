using NetConsoleDatos;
using NetConsoleDatos.Repositories;

Console.WriteLine("Acceso a datos");
/*Data01FirstConnection data = new Data01FirstConnection();
data.Conectar();
data.LeerDatos();
data.Desconectar();*/

/*Data03DeleteEnfermo data03 = new Data03DeleteEnfermo();

//Mostramos los enfermos antes de eliminar uno
await data03.LeerEnfermosAsync();
Console.WriteLine("Introduce el numero de inscripcion del enfermo a eliminar");
int inscripcion = Convert.ToInt32(Console.ReadLine());
await data03.DeleteEnfermoAsync(inscripcion);
*/


/*Data02Parametros data02 = new Data02Parametros();
data02.Conectar();
Console.WriteLine("Introduce el numero de departamento");
int deptNo = Convert.ToInt32(Console.ReadLine());

await data02.BuscarEmpleadoAsync(deptNo);
data02.Desconectar();
*/

/*//Clase para leer salas y cambiar el nombre de una sala
Data04Salas data04 = new Data04Salas();
//Mostramos las salas antes de cambiar el nombre de una sala
await data04.LeerSalasAsync();
//Pedimos el nombre antiguo y el nuevo nombre de la sala
Console.WriteLine("Introduce el nombre antiguo de la sala");
string nombreAntiguo = Console.ReadLine();
Console.WriteLine("Introduce el nombre nuevo de la sala");
string nombreNuevo = Console.ReadLine();
await data04.CambiarNombreSalaAsync(nombreAntiguo, nombreNuevo);
//Mostramos las salas despues de cambiar el nombre de una sala
await data04.LeerSalasAsync();
*/

RepositorySalas repository = new RepositorySalas();
//Mostramos las salas antes de cambiar el nombre de una sala
List<string> salas = await repository.GetStringsAsync();
foreach (string sala in salas)
{
    Console.WriteLine(sala);
}
//Pedimos el nombre antiguo y el nuevo nombre de la sala
Console.WriteLine("Introduce el nombre antiguo de la sala");
string nombreAntiguo = Console.ReadLine();
Console.WriteLine("Introduce el nombre nuevo de la sala");
string nombreNuevo = Console.ReadLine();
int filasAfectadas = await repository.ActualizarNombreSalaAsync(nombreAntiguo, nombreNuevo);
Console.WriteLine($"Se han afectado {filasAfectadas} filas.");
salas.Clear();
//Mostramos las salas despues de cambiar el nombre de una sala
salas = await repository.GetStringsAsync();
foreach (string sala in salas)
{
    Console.WriteLine(sala);
}

Console.WriteLine("Fin del programa");
Console.ReadKey();
