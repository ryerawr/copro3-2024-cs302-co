using System;
namespace GameTaskPerformanceNamespace
{
    public class GameCreditClass
    {
        public void Credit()
        {
            static void Print(string text, int Sleep = 50)
            {
                foreach (char c in text)
                {
                    Console.Write(c);
                    Thread.Sleep(Sleep);
                }
                Console.WriteLine();
            }
            Console.Clear();
            Console.WriteLine("Credits");
            Print("Ryan Jedrick Co: \nDesign & Development of Bluebirds Meadows\n2025\nRye Senyorito\nThis farming game lets players experience a calm and cozy countryside life. You can grow crops, raise animals, and build the farm of your dreams at your own pace. Every day brings new tasks, discoveries, and rewards. It’s a relaxing escape where hard work turns into a thriving homestead.");
            Console.ReadKey();

            string response = string.Empty;
            while (response != "1" && response != "2")
            {
                Console.WriteLine("\nWould you like to return to the main menu?");
                Console.WriteLine("[1] Yes");
                Console.WriteLine("[2] No");
                response = Console.ReadLine().Trim();

                if (response == "1")
                {
                    Console.Clear();
                    MainMenu.Main(new string[] { });
                    return;
                }
                else if (response == "2")
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid input! ");
                }
            }
        }
    }
}