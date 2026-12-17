using NetCoreDatos;
using NetCoreDatos.Repositories;

Console.WriteLine("Acceso a datos");
RepositorySalas repo = new RepositorySalas();
List<string> salas = await repo.GetSalasAsync();
foreach (string s in salas)
{
    Console.WriteLine(s);
}

Console.WriteLine("Nombre de la sala a modificar");
string oldname = Console.ReadLine();
Console.WriteLine("Nuevo nombre de la sala");
string newname = Console.ReadLine();
int registros = await repo.UpdateNombreSalaAsync(oldname, newname);
Console.WriteLine($"Filas afectadas: {registros}");
salas.Clear();
salas = await repo.GetSalasAsync();
foreach (string s in salas)
{
    Console.WriteLine(s);
}

Console.WriteLine("Fin del programa");
