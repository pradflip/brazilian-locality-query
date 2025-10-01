using brazilian_locality_query.Models;
using brazilian_locality_query.Services;

Console.WriteLine("Bem vindo a consulta de localidades BR!");
Console.WriteLine("");
Console.WriteLine("Regioes:");

RegionServices regionServices = new RegionServices();
var regions = await regionServices.GetRegionsAsync();

if (regions != null && regions.Count > 0)
    foreach (Region item in regions)
    {
        Console.WriteLine($"Id: {item.Id}, Nome: {item.Nome}, Sigla: {item.Sigla}");
    }
else
{
    Console.WriteLine("Nenhuma regiao encontrada.");
}



