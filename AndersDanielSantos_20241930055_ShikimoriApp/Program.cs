using AndersDanielSantos_20241930055_ShikimoriApp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        ShikimoriService service = new ShikimoriService();

        Console.WriteLine("===== APP SHIKIMORI API =====");
        Console.WriteLine("1. Listar Animes");
        Console.WriteLine("2. Buscar Anime por ID");
        Console.Write("Seleccione una opción: ");

        string opcion = Console.ReadLine();

        if (opcion == "1")
        {
            List<Anime> animes = await service.ObtenerAnimesAsync();

            Console.WriteLine("\n--- Lista de Animes ---");

            foreach (var anime in animes)
            {
                Console.WriteLine($"ID: {anime.Id}");
                Console.WriteLine($"Nombre: {anime.Name}");
                Console.WriteLine($"Score: {anime.Score}");
                Console.WriteLine($"Estado: {anime.Status}");
                Console.WriteLine($"Episodios: {anime.Episodes}");
                Console.WriteLine("---------------------------");
            }
        }
        else if (opcion == "2")
        {
            Console.Write("Ingrese el ID del anime: ");
            int id = int.Parse(Console.ReadLine());

            Anime anime = await service.ObtenerAnimePorIdAsync(id);

            Console.WriteLine("\n--- Detalles del Anime ---");
            Console.WriteLine($"Nombre: {anime.Name}");
            Console.WriteLine($"Score: {anime.Score}");
            Console.WriteLine($"Estado: {anime.Status}");
            Console.WriteLine($"Episodios: {anime.Episodes}");
        }
        else
        {
            Console.WriteLine("Opción inválida.");
        }

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}