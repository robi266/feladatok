using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheatre
{
    internal class Cinema
    {
        public string Name { get; set; }
        private int nrOfRooms;
        public int NrOfRooms 
        { 
            get 
            {
                return nrOfRooms;
            }
            set 
            {
                if (value > -1) 
                {
                    nrOfRooms = value;
                }
            }
        }
        public List<Movie> Movies { get; set; }
        public Dictionary<int, List<Movie>> Screenings { get; set; }
        public Cinema(string name, int numberofrooms, List<Movie> movies )
        {
            Name = name;
            NrOfRooms = numberofrooms;
            Movies = movies;
            Screenings = new Dictionary<int, List<Movie>>();
        }
        public Cinema(string name, int numberofrooms) 
        {
            Name=name;
            NrOfRooms = numberofrooms;
            Movies = new List<Movie>();
            Screenings = new Dictionary<int, List<Movie>>();
        }
        public bool AddMovie(Movie movie) 
        {
            for (int i = 0; i < Movies.Count; i++) 
            {
                if (Movies[i].Title == movie.Title)
                {
                    return false;
                }
            }
            Movies.Add(movie);
            return true;

            
            
        }

        public int AverageInYear(int year)
        {
            int avg = 0;
            int oszt = 0;
            for (int i = 0; i < Movies.Count; i++)
            {
                if (Movies[i].PubYear == year)
                {
                    avg += Movies[i].Length;
                    oszt++;
                }
                
            }
            Console.WriteLine(avg / oszt);
            return avg / oszt;
        }

        public void InitEmptyCinema() 
        {
            for (int i = 1; i < NrOfRooms + 1; i++) 
            {
                Screenings[i] = new List<Movie>();
            }
        }

        public void RoomExistsAndPrint(int szoba) 
        {
            bool otherexist = false;
            otherexist = Screenings.ContainsKey(szoba);
            if (otherexist)
            {
                List<Movie> teremketto = Screenings[szoba];
                for (int i = 0; i < teremketto.Count; i++)
                {
                    Console.WriteLine(teremketto[i].Title);
                }
            }
            else
            {
                Console.WriteLine("Nem létezik");
            }
        }
    }
}
