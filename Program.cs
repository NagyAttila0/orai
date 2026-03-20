using ConLeaderBoard.Models;
using System.Linq.Expressions;

namespace ConLeaderBoard
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LeaderBoard flipper = new LeaderBoard(12);

            flipper.AddResult("Kiss Béla", 145);
            flipper.AddResult("Mákos Álmos", 167);
            flipper.AddResult("Tépett Béla", 34);

            flipper.AddResult("Szabó Éva", 145);
            flipper.AddResult("Best Ádám", 210);
            //flipper.AddResult("Tépett Béla", 134);
            flipper.AddResult("Marok Csilla", 145);
            flipper.AddResult("Nagy Márta", 210);
            flipper.AddResult("Sas Péter", 98);

            flipper.AddResult("1", 105);
            flipper.AddResult("2", 105);
            flipper.AddResult("3", 105);
            flipper.AddResult("4", 105);
            flipper.AddResult("5", 105);

            //foreach (var item in flipper.GetBoard())
            //{
            //    Console.WriteLine(item);
            //}
            
            //var result = flipper.GetResults(1);
            //foreach(var help in result)
            //{
            //    Console.WriteLine($"The selected player: {help.Name}, points: {help.Point}, date: {help.Date}.");
            //}
            //Console.WriteLine("The player who cheated has been removed!");
            //flipper.RemoveResult("Nagy Márta");
            //Console.WriteLine("The new leaderboard!");
            //foreach (var item in flipper.GetBoard())
            //{
            //    Console.WriteLine(item);
            //}
            //flipper.Reset();
            //Console.WriteLine("The leaderbord has been deleted!");
            int valasztas = 0;
            
            while (valasztas != 5) 
            {
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("1. Hozzáadás");
                Console.WriteLine("2. Törlés név szerint");
                Console.WriteLine("3. Adatok index szerint");
                Console.WriteLine("4. Statisztikák");
                Console.WriteLine("5. Törlés");
                Console.WriteLine("--------------------------------------");
                if (!int.TryParse(Console.ReadLine(), out valasztas)) continue;
                
                switch (valasztas)
                {
                    case 1:
                        
                        Console.WriteLine("Kérem a nevet");
                        string nev = Console.ReadLine();
                        Console.WriteLine("Kérem a pontot");
                        int pont = Convert.ToInt32(Console.ReadLine());
                        flipper.AddResult(nev, pont); break;
                    case 2:
                        Console.WriteLine("Kérem a törlendő nevet");
                        string torlendoString = Console.ReadLine();
                        flipper.RemoveResult(torlendoString); break;
                    case 3:
                        Console.WriteLine("Kérem az indexet");
                        int index = Convert.ToInt32(Console.ReadLine());
                        var result = flipper.GetResults(index);
                        foreach(var help in result)
                        {
                            Console.WriteLine($"The selected player: {help.Name}, points: {help.Point}, date: {help.Date}.");
                        }

                       ; break;
                    case 4:
                        foreach (var item in flipper.GetBoard())
                        {
                            Console.WriteLine(item);
                        }
                        ; break;
                    case 5: flipper.Reset(); break;
                }
            }
           
        }

    }
}
