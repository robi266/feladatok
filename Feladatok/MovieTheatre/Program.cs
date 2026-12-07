using System.Reflection.Metadata.Ecma335;
using System.Windows.Markup;

namespace MovieTheatre
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Movie action1 = new Movie("Action 1", 110, 2026);
            Movie action2 = new Movie("Action 2", 139, 2026);
            Movie comedy1 = new Movie("Comedy 1", 123, 2025);
            Movie comedy2 = new Movie("Comedy 2", 98, 1994);
            Movie historical1 = new Movie("Historical 1", 76, 2000);

            Cinema puskas = new Cinema("Puskas", 4);

            Console.WriteLine(puskas.AddMovie(action1));
            Console.WriteLine(puskas.AddMovie(action2));
            Console.WriteLine(puskas.AddMovie(comedy1));
            Console.WriteLine(puskas.AddMovie(comedy2));
            Console.WriteLine(puskas.AddMovie(historical1));
            Console.WriteLine(puskas.AddMovie(action1));

            Movie kettes = puskas.Movies[2];
            Console.WriteLine(kettes.Title);
            Movie csere = new Movie("Csere", 140, 2026);

            for (int i = 0; i < puskas.Movies.Count; i++) 
            {
                if (i == 1) 
                {
                    puskas.Movies.Insert(i, csere);
                    break;
                }
            }
            for (int i = 0; i < puskas.Movies.Count; i++) 
            {
                Console.WriteLine($"{puskas.Movies[i].Title}    {puskas.Movies[i].Length}   {puskas.Movies[i].PubYear}");
            }
            historical1.Length = 100;
            Console.WriteLine("\n");

            //3
            int shortest = puskas.Movies[0].Length;
            int avg2026 = 0;
            int i2026 = 0;
            foreach (Movie movie in puskas.Movies)            
            {
                if (shortest > movie.Length) 
                {
                    shortest = movie.Length;
                }
                if (movie.PubYear == 2026) 
                {
                    avg2026 += movie.Length;
                    i2026++;
                }
                
            }
            Console.WriteLine(shortest);
            Console.WriteLine(avg2026 / i2026);

            puskas.AverageInYear(2000);

            Console.WriteLine("\n");

            //4
            puskas.InitEmptyCinema();

            puskas.Screenings[1].Add(action1);
            puskas.Screenings[1].Add(action2);
            puskas.Screenings[2].Add(comedy1);
            puskas.Screenings[2].Add(comedy2);
            puskas.Screenings[3].Add(historical1);

            //5

            Console.WriteLine(puskas.Screenings.Values.Count);

            foreach (KeyValuePair<int, List<Movie>> kulcsok in puskas.Screenings) 
            {
                Console.WriteLine(kulcsok.Key);
            }
            bool exist2 = false;
            bool otherexist = false;
            otherexist = puskas.Screenings.ContainsKey(2);
            if (otherexist)
            {
                List<Movie> teremketto = puskas.Screenings[2];
                for (int i = 0; i < teremketto.Count; i++)
                {
                    Console.WriteLine(teremketto[i].Title);
                }
            }
            else 
            {
                Console.WriteLine("Nem létezik");
            }
            
            Console.WriteLine(otherexist);
            foreach (KeyValuePair<int, List<Movie>> kulcsok in puskas.Screenings) 
            {
                int kulcs = kulcsok.Key;
                List<Movie> movies = kulcsok.Value;
                if (kulcs == 2) 
                {
                    exist2 = true;

                }
                foreach (Movie movie in movies) 
                {
                    
                    Console.WriteLine($"{movie.Title}    {movie.Length} {movie.PubYear}");
                }
            }
            Console.WriteLine(exist2);

            Console.WriteLine("\n");
            //6
            puskas.RoomExistsAndPrint(3);

            puskas.RoomExistsAndPrint(6);
            

        }
    }
}
