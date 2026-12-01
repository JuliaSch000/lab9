using FirstDungeonMap.App.UI;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.App;

public static class Program
{
    private const int PlayerX = 2;
    private const int PlayerY = 2;

    public static void Main()
    {
        Console.WriteLine("=== PIERWSZA MAPA LOCHU ===");
        Console.WriteLine("Wybierz zadanie 1–7:");

        if (!int.TryParse(Console.ReadLine(), out int taskNumber) || taskNumber < 1 || taskNumber > 7)
        {
            Console.WriteLine("Niepoprawny numer zadania.");
            return;
        }

        switch (taskNumber)
        {
            case 1: Task1(); break;
            case 2: Task2(); break;
            case 3: Task3(); break;
            case 4: Task4(); break;
            case 5: Task5(); break;
            case 6: Task6(); break;
            case 7: Task7(); break;
        }
    }

    private static void Task1()
    {
        char[,] map =
        {
            { '#', '#', '#', '#', '#' },
            { '#', '.', '.', '>', '#' },
            { '#', '.', '.', '.', '#' },
            { '#', '#', '#', '#', '#' }
        };

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for(int x = 0; x < map.GetLength(1); x++)
            {
                Console.Write($"{map[y, x]}");
            }
            Console.WriteLine("");
        }

        Console.WriteLine("");

        // TODO: wyświetl mapę wierszami za pomocą dwóch pętli.
        
        
        
        Console.WriteLine($"Mapa ma {map.GetLength(0)} wiersze i {map.GetLength(1)} kolumn.");
        Console.WriteLine($"Długość mapy: {map.Length}");
    }

    private static void Task2()
    {
        int width = 7;
        int height = 12;
        char[,] map = DungeonMap.Create(height, width);

        MapRenderer.Print(map);

        width = 5;
        height = 8;
        char[,] map2 = DungeonMap.Create(height, width);

        MapRenderer.Print(map2);

        width = 4;
        height = 20;
        char[,] map3 = DungeonMap.Create(height, width);

        MapRenderer.Print(map3);
    }

    private static void Task3()
    {
        
        char[,] map = DungeonMap.Create(7, 12);
        map[3, 5] = '$';
        map[10, 1] = '>'; // y = 1, x = 10
        // TODO: dodaj wyjście, skarb i przeszkody.
        MapRenderer.Print2(map);
    }

    private static void Task4()
    {
        
        char[,] map = DungeonMap.CreateSample();
        // TODO: wyświetl '@' jako nakładkę, nie zapisując go do mapy.
        MapRenderer.Print3(map, PlayerX, PlayerY);
    }

    private static void Task5()
    {
        char[,] map = DungeonMap.CreateSample();
        int[,] coordinates = { { 2, 2 }, { 0, 0 }, { -1, 2 }, { 2, -1 }, { 12, 3 }, { 3, 7 }, { 10, 1 }};

        for (int i = 0; i < coordinates.GetLength(0); i++)
        {
            int x = coordinates[i, 0];
            int y = coordinates[i, 1];
            // 0 -> 7
            // 1 -> 12
            Console.WriteLine($"({x}, {y}) -> wewnątrz: {DungeonMap.IsInside(map, x, y)}, dostępne: {DungeonMap.IsWalkable(map, x, y)}");
        }
    }

    private static void Task6()
    {
        char[,] map = DungeonMap.CreateSample();
        MapRenderer.Print(map, PlayerX, PlayerY);
        Console.WriteLine("Rozmiar: 12 x 7");
        Console.WriteLine("\nŚciany: ");
        Console.Write(DungeonMap.CountSymbol(map, '#'));
        Console.WriteLine("\nPodłoga: ");
        Console.Write(DungeonMap.CountSymbol(map, '.'));
        Console.WriteLine("\nSkarby: ");
        Console.Write(DungeonMap.CountSymbol(map, '$'));
        DungeonMap.TryFindSymbol(map, '>', out int foundX, out int foundY);
        Console.WriteLine($"\nWyjście: x={foundX}, y={foundY}");
        
    }

    private static void Task7()
    {
        char[,] map = DungeonMap.CreateSample7();
        MapRenderer.Print7(map, 11, 3);
        MapRenderer.PrintLegend();
    }
}
