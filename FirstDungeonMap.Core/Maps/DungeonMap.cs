namespace FirstDungeonMap.Core.Maps;

public static class DungeonMap
{
    public static char[,] Create(int width, int height)
    {
        char[,] map = new char[height, width];

        if(height > 3 && width > 3)
        {

        for (int y = 0; y < width; y++)
        {
            for(int x = 0; x < height; x++)
            {
                if(x == 0 || y == 0 || x == (height - 1)  || y == (width - 1))
                {
                    map[x,y] = '#';
                }
                else
                {
                    map[x,y] = '.';
                }
            }
        }
        }
        else
        {
            Console.WriteLine("Niepoprawny rozmiar: Podaj liczbę większą od 3.");
        }

        // TODO: zbuduj podłogę i ściany na krawędziach.
        return map;
    }


    

    public static char[,] CreateSample()
    {
        
        char[,] map = Create(12, 7);
        map[1, 11] = '>';
        map[3, 4] = '#';
        map[3, 5] = '#';
        map[4, 8] = '$';
        return map;
    }

    public static char[,] CreateSample7() // do zadania 7
    {
        
        char[,] map = Create(15, 8);
        map[3, 14] = '>';
        map[5, 0] = '.';
        map[1, 7] = '#';
        map[2, 7] = '#';
        map[3, 7] = '#';
        
        map[5, 7] = '#';
        map[6, 7] = '#'; // six sevennnn
        map[7, 7] = '#'; 
        map[6, 9] = '$';
        map[2, 3] = '$';  
        return map;
    }

    public static bool IsInside(char[,] map, int x, int y)
    {
        // TODO: sprawdź cztery granice przed odczytem map[y, x].
        
        
        return 0 <= x && x < map.GetLength(1) && 0 <= y && y < map.GetLength(0);
        
        
        
    }

    public static bool IsWalkable(char[,] map, int x, int y)
    {

        return 0 < x && x < map.GetLength(1) - 1 && 0 < y && y < map.GetLength(0) - 1;
        // TODO: pole jest dostępne, gdy leży na mapie i nie jest ścianą.
        
    }

    public static int CountSymbol(char[,] map, char symbol)
    {
        int amount = 0;
        // TODO: policz wystąpienia symbolu na całej mapie.
        foreach (char thing in map)
        {
            if (thing == symbol)
            {
                amount++;
            }
        }
        return amount;
    }

    public static bool TryFindSymbol(char[,] map, char symbol, out int foundX, out int foundY)
    {
        // TODO: zwróć współrzędne pierwszego wystąpienia.
        foundX = -1;
        foundY = -1;
        int x = -1;
        int y = -1;
        foreach (char thing in map)
        {
            
            x++;
            if (x == map.GetLength(1))
            {
                y = x / map.GetLength(1);
                x = -1;
            }
            if (thing == symbol)
            {
                foundY = y;
                foundX = x;
                return true;
            }
        }


        
        return false;
    }
}
