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
                    count++; ;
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
            Dinosaur rocky = new Dinosaur("Rocky", 18, 5000, false);
            Dinosaur claw = new Dinosaur("Claw", 10, 2000, true);
            Dinosaur pip = new Dinosaur("Pip", 1, 2, true);

            dinosaurList.Add(rocky);
            dinosaurList.Add(claw);
            dinosaurList.Add(pip);

            Dinosaur flash = new Dinosaur("Flash", 4, 200, false);
            dinosaurList.Add(flash);
            Dinosaur amber = new Dinosaur("Amber", 7, 900, false);
            dinosaurList.Add(amber);
            int k = 0;
            /*
            while (dinosaurList.Count > k) 
            {

            }
            
            for (int i = 0; i < dinosaurList.Count; i++) 
            {
                Console.WriteLine( dinosaurList[i].Name );
            }
            */


            //-------------------------------------------------------------------------





            Console.WriteLine("\n");

            Dictionary<int, int> visitorCounts = new Dictionary<int, int>()
            {
                [101] = 350,
                [102] = 420,
                [103] = 280,
                [104] = 510,
                [105] = 650
            };

            Dictionary<int, double> ticketPrices = new Dictionary<int, double>()
            {
                [1] = 25.0,
                [2] = 15.0,
                [3] = 18.5,
                [4] = 65.0
            };
            int visitsum = 0;
            foreach (KeyValuePair<int, int> visitorCountsSum in visitorCounts)
            {
                int ertek = visitorCountsSum.Value;

                visitsum += visitorCountsSum.Value;
            }
            int visitavg = visitsum / visitorCounts.Count;
            Console.WriteLine($"Az átlag: {visitavg}");

            foreach (KeyValuePair<int, int> visitorCountsAbove in visitorCounts)
            {
                int kulcs = visitorCountsAbove.Key;
                int ertek = visitorCountsAbove.Value;

                if (ertek > visitavg)
                {
                    Console.WriteLine($"kulcs: {kulcs}  érték: {ertek}");
                }
            }

            Dictionary<int, int> tobbMint500 = new Dictionary<int, int>()
            {

            };

            foreach (KeyValuePair<int, int> felvetel in visitorCounts) 
            {
                int kulcs = felvetel.Key;
                int ertek = felvetel.Value;

                if (ertek >= 500) 
                {
                    tobbMint500[kulcs] = ertek;
                }
                
            }
            foreach (KeyValuePair<int, int> kiír in tobbMint500) 
            {
                Console.WriteLine($"{kiír.Key}  {kiír.Value}");
            }
            Console.WriteLine();

            int beker101 = 101;
            int beker200 = 200;
            bool vane101 = false;
            bool vane200 = false;
            foreach (KeyValuePair<int, int> hely in visitorCounts) 
            {
                if (beker101 == hely.Key)
                {
                    Console.WriteLine(hely.Value);
                    vane101 = true;
                    break;
                }
                if (beker200 == hely.Key) 
                {
                    Console.WriteLine(hely.Value);
                    vane200 = true;
                    break;
                }

                
            }
            if (!vane101)             
            {
                Console.WriteLine("Azonosító nem létezik");
            }
            if (!vane200) 
            {
                Console.WriteLine("Azonosító nem létezik");
            }

            Console.WriteLine("\n") ;
            double totalMoney = 0;
            double ar1 = ticketPrices[1];
            double money = 0;
            
            foreach (KeyValuePair<int, int> bejövetel in visitorCounts) 
            {
                     
                    
                money = ar1 * bejövetel.Value;
                totalMoney += money;
                Console.WriteLine($"napi bejövetel: {money}");
                    
            }
            
            Console.WriteLine($"Teljes bejövetel: {totalMoney}");

            Console.WriteLine();
            double min = ticketPrices[1];
            double max = ticketPrices[1];
            foreach (KeyValuePair<int, double> valami in ticketPrices) 
            {
                if (min > valami.Value) 
                {
                    min = valami.Value;
                }
                if (max < valami.Value) 
                {
                    max = valami.Value;
                }
            }

            double kulonbseg = max - min;
            Console.WriteLine(kulonbseg);




            //------------------------------------------------------



            Console.WriteLine("\n");


            Dictionary<int, Exhibit> exhibits = new Dictionary<int, Exhibit>()
            {
                [101] = new Exhibit("Predator Valley",100),
                [102] = new Exhibit("Green Valley",150),
                [103] = new Exhibit("Dino Nursery",50)
            };

            Dictionary<int, Dinosaur> dignok = new Dictionary<int, Dinosaur>()
            {
                [101] = new Dinosaur("Hunter",12,7000,true),
                [101] = new Dinosaur("Fang",8,2000,true),
                [102] = new Dinosaur("Greeny",15,5000,false),
                [102] = new Dinosaur("Longneck",25,20000,false),
                [103] = new Dinosaur("Baby",1,5,true),
            };

            foreach (KeyValuePair<int, Exhibit> cig in exhibits) 
            {
                foreach (KeyValuePair<int, Dinosaur> dig in dignok) 
                {
                    double exhWeight = 0;
                    int exhAvgAge = 0;
                    int szamlalo = 0;
                    if (cig.Key == dig.Key) 
                    {
                        exhWeight += dig.Value.Weight;
                        exhAvgAge += dig.Value.Age;
                        szamlalo++;
                    }
                    exhAvgAge = exhAvgAge / szamlalo;
                    //Ismeretlen okból lenullázódik már itt
                    Console.WriteLine($" Összsúly: {exhWeight}  Átlagkor: {exhAvgAge}");

                    exhAvgAge = 0;
                    exhWeight = 0;
                    szamlalo = 0;


                }
            }

            
            
        }
    }
}
