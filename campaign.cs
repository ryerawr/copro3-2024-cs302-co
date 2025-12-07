using System;
using System.Threading;

namespace GameTaskPerformanceNamespace
{
    public class CampaignClass
    {
        public void Campaign()
        {
            TextOne();
            TextTwo();
            TextThree();

            Console.Clear();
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

        public void TextOne()
        {
            Console.Clear();

            void Dialogue(string text, int delay)
            {
                foreach (char c in text)
                {
                    Console.Write(c);
                    Thread.Sleep(delay);
                }
            }

            Dialogue(@" 
For generations, Bluebirds Meadows was a valley of life, color, and song. Rolling fields of blue-tinted wildflowers swayed with the wind, 
and flocks of bright bluebirds danced across the sky like living ribbons. Farmers from distant villages traveled here to learn its secrets, 
and merchants came to trade the meadow’s prized harvests. But as the years passed, the land slowly faded. The flowers thinned, the bluebirds grew scarce, 
and the once-thriving farms fell silent—waiting for someone who could bring life back to the valley.", 30);
            Console.ReadKey(true);
        }
        public void TextTwo()
        {
            Console.Clear();


            void Dialogue(string text, int delay)
            {
                foreach (char c in text)
                {
                    Console.Write(c);
                    Thread.Sleep(delay);
                }
            }

            Dialogue(@" 
Now, after a long journey, you arrive at the edge of Bluebirds Meadows. 
Before you stands your new farm: weathered but sturdy, with soil rich beneath its tired surface. 
The air carries faint traces of the old meadow’s sweetness, as if the land remembers what it used to be. 
Though the fences are broken, the fields overgrown, and the tools worn with age, there is promise here—a quiet hope that with care and dedication, 
the meadows can bloom again.", 30);
            Console.ReadKey(true);
        }
        public void TextThree()
        {
            Console.Clear();

            void Dialogue(string text, int delay)
            {
                foreach (char c in text)
                {
                    Console.Write(c);
                    Thread.Sleep(delay);
                }
            }

            Dialogue(@" 
But restoring Bluebirds Meadows will mean more than planting seeds and tending crops. 
Strange weather has begun sweeping through the valley, wild creatures behave unpredictably, 
and forgotten secrets lie hidden beneath layers of earth and history. As the new caretaker, you hold the chance to revive the land, 
uncover its stories, and return the bluebirds to their rightful sky. Your journey begins now—one step, one seed, and one sunrise at a time.", 30);
            Console.ReadKey(true);
        }

    }
}