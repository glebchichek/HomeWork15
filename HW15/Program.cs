using System.Text;
using System.Text.Json;

namespace HW15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Работа с массивом целых чисел ===\n");

            int[] array = ReadArray();

            Console.WriteLine("Исходный массив: " + string.Join(", ", array));

            Console.WriteLine("Выберите фильтр:");
            Console.WriteLine("1 — Удалить простые числа");
            Console.WriteLine("2 — Удалить числа Фибоначчи");
            int filter = int.Parse(Console.ReadLine());

            array = filter == 1 ? RemovePrimes(array) : RemoveFibonacci(array);
            Console.WriteLine("Массив после фильтрации: " + string.Join(", ", array));

            string fileName = "array.json";
            SerializeArray(array, fileName);
            Console.WriteLine($"Массив сохранён в {fileName}");

            int[] loadedArray = DeserializeArray(fileName);
            Console.WriteLine("Массив загружен из файла: " + string.Join(", ", loadedArray));


            //2
            //List<Album> albums = new List<Album>();

            //Console.Write("Сколько альбомов добавить? ");
            //int albumCount = int.Parse(Console.ReadLine());

            //for (int i = 0; i < albumCount; i++)
            //{
            //    Console.WriteLine($"\n--- Альбом {i + 1} ---");
            //    Album a = new Album();
            //    a.Input();
            //    albums.Add(a);
            //}

            //Console.WriteLine("\n=== Все альбомы ===");
            //foreach (var a in albums)
            //    a.Print();

            //string fileName = "albums.json";
            //string json = JsonSerializer.Serialize(albums);
            //File.WriteAllText(fileName, json);
            //Console.WriteLine($"\nМассив альбомов сохранён в {fileName}");

            //string read = File.ReadAllText(fileName);
            //List<Album> loadedAlbums = JsonSerializer.Deserialize<List<Album>>(read);
            //Console.WriteLine("\nЗагруженные альбомы:");
            //foreach (var a in loadedAlbums)
            //    a.Print();
        }

        //1
        static int[] ReadArray()
        {
            Console.Write("Введите элементы массива через пробел: ");
            return Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        }

        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }

        static bool IsFibonacci(int n)
        {
            if (n < 0) return false;
            int a = 0, b = 1;
            while (a < n)
            {
                int temp = a;
                a = b;
                b = temp + b;
            }
            return a == n;
        }

        static int[] RemovePrimes(int[] arr) => arr.Where(x => !IsPrime(x)).ToArray();
        static int[] RemoveFibonacci(int[] arr) => arr.Where(x => !IsFibonacci(x)).ToArray();

        static void SerializeArray(int[] array, string fileName)
        {
            string json = JsonSerializer.Serialize(array);
            File.WriteAllText(fileName, json);
        }

        static int[] DeserializeArray(string fileName)
        {
            string json = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<int[]>(json);
        }
    }

    //2
    class Song
    {
        public string Title { get; set; }
        public int Duration { get; set; }
        public string Genre { get; set; }
    }

    class Album
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public int Year { get; set; }
        public int Duration { get; set; }
        public string Studio { get; set; }
        public List<Song> Songs { get; set; } = new List<Song>();

        public void Input()
        {
            Console.Write("Название альбома: ");
            Title = Console.ReadLine();

            Console.Write("Исполнитель: ");
            Artist = Console.ReadLine();

            Console.Write("Год выпуска: ");
            Year = int.Parse(Console.ReadLine());

            Console.Write("Студия: "); 
            Studio = Console.ReadLine();

            Console.Write("Сколько песен добавить? ");
            int count = int.Parse(Console.ReadLine());
            Duration = 0;
            for (int i = 0; i < count; i++)
            {
                Song s = new Song();
                Console.WriteLine($"Песня {i + 1}:");
                Console.Write("  Название: ");
                s.Title = Console.ReadLine();

                Console.Write("  Длительность (сек): ");
                s.Duration = int.Parse(Console.ReadLine());

                Console.Write("  Жанр: ");
                s.Genre = Console.ReadLine();
                Songs.Add(s);
                Duration += s.Duration;
            }
        }
        public void Print()
        {
            Console.WriteLine($"\nАльбом: {Title} - {Artist} ({Year})");
            Console.WriteLine($"Студия: {Studio}, Общая длительность: {Duration} сек");
            Console.WriteLine("Песни:");
            foreach (var s in Songs)
                Console.WriteLine($"  - {s.Title} ({s.Duration} сек, {s.Genre})");
        }
    }
}
