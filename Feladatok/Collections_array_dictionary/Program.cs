namespace Collections_array_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] dailyVisitors = new int[] { 120, 180, 50, 240, 300 };
            Dinosaur rex = new Dinosaur("Rex", 12, 8000, true);
            Dinosaur blue = new Dinosaur("Blue", 5, 150, true);
            Dinosaur leafy = new Dinosaur("Leafy", 20, 6000, false);
            Dinosaur spike = new Dinosaur("Spike", 15, 4000, false);
            Dinosaur tiny = new Dinosaur("Tiny", 2, 3, true);
            Dinosaur thunder = new Dinosaur("Thunder", 30, 25000, false);

            Dinosaur[] dinosaurs = new Dinosaur[] { rex, blue, leafy, spike, tiny, thunder };

            double avg = dailyVisitors.Average();
            Console.WriteLine(avg);

            for (int i = 0; i < dailyVisitors.Length; i++)
            {
                if (avg < dailyVisitors[i])
                {
                    Console.WriteLine($"sorszám: {i}    érték: {dailyVisitors[i]}");
                }
            }

            double husavg = 0;
            double novavg = 0;
            int husevo = 0;
            int novevo = 0;
            for (int i = 0; i < dinosaurs.Length; i++)
            {
                if (dinosaurs[i].IsCarnivore)
                {
                    husavg += dinosaurs[i].Weight;
                    husevo++;
                }
                else
                {
                    novavg = dinosaurs[i].Weight;
                    novevo++;
                }
            }
            Console.WriteLine(husavg / husevo);
            Console.WriteLine(novavg / novevo);

            int fiatalnov = 100000;
            int fiatalindex = 0;
            for (int i = 0; i < dinosaurs.Length; i++)
            {
                if (dinosaurs[i].IsCarnivore == false)
                {
                    if (dinosaurs[i].Age < fiatalnov)
                    {
                        fiatalnov = dinosaurs[i].Age;
                        fiatalindex = i;
                    }
                }
            }
            Console.WriteLine($"{fiatalindex}    {dinosaurs[fiatalindex].Name}  {dinosaurs[fiatalindex].Age}");

            double[] tomeg = new double[dinosaurs.Length];

            for (int i = 0; i < dinosaurs.Length; i++)
            {
                tomeg[i] = dinosaurs[i].Weight / 1000;
                Console.WriteLine($"{dinosaurs[i].Name}: {tomeg[i]}t");
            }
            
          
            int count = 0;
            for (int i = 0; i < dinosaurs.Length; i++)
            {
                if (dinosaurs[i].Age > 10 && dinosaurs[i].Weight > 5000)
                {
                    count++;;
                }

            }
            Dinosaur[] dinosover10 = new Dinosaur[count];
            int n = 0;
            for (int i = 0; i < dinosaurs.Length; i++)
            {
                if (dinosaurs[i].Age > 10 && dinosaurs[i].Weight > 5000)
                {
                    dinosover10[n] = dinosaurs[i];
                    n++;
                }

            }

            Dinosaur[] dinosover10Rev = dinosover10.Reverse().ToArray();

            foreach (var d in dinosover10Rev) 
            {
                Console.WriteLine(d.Name);
            }
           
            Console.WriteLine("\n");

            List<Dinosaur> dinosaurList = new List<Dinosaur>();
            Dinosaur rocky= new Dinosaur("Rocky", 18, 5000, false);
            Dinosaur claw = new Dinosaur("Claw", 10, 2000, true);
            Dinosaur pip = new Dinosaur("Pip", 1, 2, true);

            dinosaurList.Add( rocky );
            dinosaurList.Add ( claw );
            dinosaurList.Add( pip );

            Dinosaur flash = new Dinosaur("Flash", 4, 200, false);
            dinosaurList.Add( flash );
            Dinosaur amber = new Dinosaur("Amber", 7, 900, false);
            dinosaurList.Add( amber );
            int k = 0;
            while (dinosaurList.Count > k) 
            {

            }
            
            for (int i = 0; i < dinosaurList.Count; i++) 
            {
                Console.WriteLine( dinosaurList[i].Name );
            }

            
        }
    }
}
