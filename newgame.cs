using System;
using System.Data.SqlClient;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace GameTaskPerformanceNamespace
{

    public interface CharacterCustom
    {
        void NewGameCharaDetails();
        void NewGameCharaAppearance();
        void NewGameCharaAttire();
        void NewGameCharaStats();
        void NewGameBoolean();
        void UserCharacterAppearance();
    }

    public abstract class BaseClass : CharacterCustom
    {
        public abstract void NewGameCharaDetails();
        public abstract void NewGameCharaAppearance();
        public abstract void NewGameCharaAttire();
        public abstract void NewGameCharaStats();
        public abstract void NewGameBoolean();
        public abstract void UserCharacterAppearance();
    }

    public struct CharacterDet
    {
        public String Name;
        public String Gender;
        public String BodyType;
        public String SkinTone;
        public String HairStyle;
        public String HairColor;
        public String EyeColor;
        public String FacialDetail;
        public String OutfitStyle;
        public String Footwear;
        public String ToolSetDesign;
        public String FarmLayout;
        public String StarterCrop;
        public String CompanionAnimal;
        public String VoiceType;
        public String WalkingStyle;
        public String DominantHand;
        public String BackpackStyle;
        public bool hasModernTheme;

        public override string ToString()
        {
            return $"Name: {Name}\nGender: {Gender}\nBody Type: {BodyType}\nSkin Tone: {SkinTone}\n" +
               $"Hair Style: {HairStyle}\nHair Color: {HairColor}\nEye Color: {EyeColor}\n" +
               $"Facial Detail: {FacialDetail}\nOutfit Style: {OutfitStyle}\nFootwear: {Footwear}\n" +
               $"Tool Set Design: {ToolSetDesign}\nFarm Layout: {FarmLayout}\nStarter Crop: {StarterCrop}\n" +
               $"Companion Animal: {CompanionAnimal}\nVoice Type: {VoiceType}\nWalking Style: {WalkingStyle}\n" +
               $"Dominant Hand: {DominantHand}\nBackpack Style: {BackpackStyle}\nModernTheme: {hasModernTheme}";
        }
    }
    public class NewGameClass : BaseClass
        {

            public class InvalidInputException : Exception
            {
                public InvalidInputException(string str) : base(str) { }
            }

            private bool hasModernTheme;
            private string input;
            private CharacterDet charaDetails = new CharacterDet();
            private int initialPoints = 10;
            private int basePoints = 5;
            private int[] baseNumberStats = { 0, 0, 0, 0, 0, 0, 0 };
            private string[] characterStats = { "Farming", "Foraging", "Fishing", "Mining", "Combat", "Cooking", "Social" };

            public NewGameClass()
            {
                this.input = string.Empty;
                this.initialPoints = 10;
            }

            public NewGameClass(string input, int initialPoints = 10, int basePoints = 5)
            {
                this.input = input;
                this.initialPoints = initialPoints;
                this.basePoints = basePoints;
            }

            public void GameClass(string input, int initialPoints = 10, int basePoints = 5)
            {
                this.input = input;
                this.initialPoints = initialPoints;
            }

            public void GameClass(string input)
            {
                this.input = input;
                this.initialPoints = 10;
            }

            public void GameClass(string input, int points)
            {
                this.input = input;
                this.initialPoints = points;
            }

            public void AllMethodCall()
            {
                NewGameCharaDetails();
                NewGameCharaAppearance();
                NewGameCharaAttire();
                NewGameCharaStats();
                NewGameBoolean();
                UserCharacterAppearance();
            }


            public override void NewGameCharaDetails()
            {
                while (true)
                {
                    Console.Write("What is your character's name? (5-16 characters): ");
                    input = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(input) || input.Length < 5 || input.Length > 16)
                    {
                        Console.WriteLine("Invalid Input! Try Again.");
                        continue;
                    }

                    string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
AttachDbFilename=C:\Users\Ryzen 7\source\repos\Bluebird Meadows\Database1.mdf;
Integrated Security=True;";
                    using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                    {
                        sqlConnection.Open();
                        SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM CharacterCustomization WHERE name = @name", sqlConnection);
                        command.Parameters.AddWithValue("@name", input);

                        if ((int)command.ExecuteScalar() > 0)
                        {
                            Console.WriteLine("This name is already taken.");
                            continue;
                        }
                    }

                    charaDetails.Name = input;
                    break;
                }                // Question 2: Gender
                Console.WriteLine("\nChoose your character's gender:");
                Console.WriteLine("[1] Male");
                Console.WriteLine("[2] Female");
                Console.WriteLine("[3] Transgender");
                Console.WriteLine("[4] Lesbian");
                Console.WriteLine("[5] Gay");
                Console.WriteLine("[6] Bisexual");
                Console.WriteLine("[7] Queer");
                Console.WriteLine("[8] Intersex");

                while (true)
                {
                    try
                    {
                        Console.Write("\nEnter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 8)
                        {
                            string[] genderOptions = { "Male", "Female", "Transgender", "Lesbian", "Gay", "Bisexual", "Queer", "Intersex" };
                            charaDetails.Gender = genderOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            throw new InvalidInputException("Invalid input, try again!");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 3: Body Type
                Console.WriteLine("\nSelect your character's body type:");
                Console.WriteLine("[1] Slim");
                Console.WriteLine("[2] Average");
                Console.WriteLine("[3] Stocky");
                Console.WriteLine("[4] Athletic");

                while (true)
                {
                    try
                    {
                        Console.Write("\nEnter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4)
                        {
                            string[] bodyTypeOptions = { "Slim", "Average", "Stocky", "Athletic" };
                            charaDetails.BodyType = bodyTypeOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }
            }

            public override void NewGameCharaAppearance()
            {
                // Question 4: Skin Tone
                Console.WriteLine("\nChoose your character's skin tone:");
                Console.WriteLine("[1] Pale");
                Console.WriteLine("[2] Beige");
                Console.WriteLine("[3] Tan");
                Console.WriteLine("[4] Espresso");
                Console.WriteLine("[5] Chocolate");

                while (true)
                {
                    try
                    {
                        Console.Write("\nEnter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 5)
                        {
                            string[] skinOptions = { "Pale", "Beige", "Tan", "Espresso", "Chocolate" };
                            charaDetails.SkinTone = skinOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 5: Hairstyle
                Console.WriteLine("\nSelect your character's hairstyle:");
                Console.WriteLine("[1] Burst Fade V CUT");
                Console.WriteLine("[2] Curly");
                Console.WriteLine("[3] Shaggy");
                Console.WriteLine("[4] Mohawks");
                Console.WriteLine("[5] Long Hair");
                Console.WriteLine("[6] Bald");

                while (true)
                {
                    try
                    {
                        Console.Write("\nEnter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 6)
                        {
                            string[] hairOptions = { "Burst Fade V CUT", "Curly", "Shaggy", "Mohawks", "Long Hair", "Bald" };
                            charaDetails.HairStyle = hairOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 6: Hair Color
                Console.WriteLine("\nChoose your character's hair color:");
                Console.WriteLine("[1] Black");
                Console.WriteLine("[2] Brown");
                Console.WriteLine("[3] White");
                Console.WriteLine("[4] Pink");
                Console.WriteLine("[5] Violet");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 5)
                        {
                            string[] hairColorOptions = { "Black", "Brown", "White", "Pink", "Violet" };
                            charaDetails.HairColor = hairColorOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 7: Eye Color
                Console.WriteLine("\nChoose your character's eye color:");
                Console.WriteLine("[1] Blue");
                Console.WriteLine("[2] Brown");
                Console.WriteLine("[3] Black");
                Console.WriteLine("[4] Green");
                Console.WriteLine("[5] Pink");

                while (true)
                {
                    try
                    {
                        Console.Write("\nEnter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 5)
                        {
                            string[] eyeOptions = { "Blue", "Brown", "Black", "Green", "Pink" };
                            charaDetails.EyeColor = eyeOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 8: Facial Detail
                Console.WriteLine("\nSelect a facial detail:");
                Console.WriteLine("[1] Freckles");
                Console.WriteLine("[2] Scar");
                Console.WriteLine("[3] Beauty Mark");
                Console.WriteLine("[4] None");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4)
                        {
                            string[] facialOptions = { "Freckles", "Scar", "Beauty Mark", "None" };
                            charaDetails.FacialDetail = facialOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }
            }

            public override void NewGameCharaAttire()
            {
                // Question 9: Outfit Style
                Console.WriteLine("\nChoose your outfit style:");
                Console.WriteLine("[1] Farmer Overalls");
                Console.WriteLine("[2] Casual Shirt");
                Console.WriteLine("[3] Explorer Gear");
                Console.WriteLine("[4] Work Jacket");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4)
                        {
                            string[] outfitOptions = { "Farmer Overalls", "Casual Shirt", "Explorer Gear", "Work Jacket" };
                            charaDetails.OutfitStyle = outfitOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 10: Footwear
                Console.WriteLine("\nSelect your footwear:");
                Console.WriteLine("[1] Flip Flops");
                Console.WriteLine("[2] Sandals");
                Console.WriteLine("[3] Boots");
                Console.WriteLine("[4] Hiking Boots");
                Console.WriteLine("[5] Basketball Shoes");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 5)
                        {
                            string[] footwearOptions = { "Flip Flops", "Sandals", "Boots", "Hiking Boots", "Basketball Shoes" };
                            charaDetails.Footwear = footwearOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 11: Tool Set Design
                Console.WriteLine("\nPick your starting tool set design:");
                Console.WriteLine("[1] Classic Wood");
                Console.WriteLine("[2] Iron-Reinforced");
                Console.WriteLine("[3] Lightweight Copper");
                Console.WriteLine("[4] Rustic Set");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4)
                        {
                            string[] toolOptions = { "Classic Wood", "Iron-Reinforced", "Lightweight Copper", "Rustic Set" };
                            charaDetails.ToolSetDesign = toolOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 12: Farm Layout
                Console.WriteLine("\nChoose your starting farm layout:");
                Console.WriteLine("[1] Wide Fields");
                Console.WriteLine("[2] Balanced Plot");
                Console.WriteLine("[3] Forest Edge");
                Console.WriteLine("[4] Riverbank");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4)
                        {
                            string[] farmOptions = { "Wide Fields", "Balanced Plot", "Forest Edge", "Riverbank" };
                            charaDetails.FarmLayout = farmOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 13: Starter Crop
                Console.WriteLine("\nPick your preferred starter crop:");
                Console.WriteLine("[1] Wheat");
                Console.WriteLine("[2] Carrot");
                Console.WriteLine("[3] Potato");
                Console.WriteLine("[4] Turnip");
                Console.WriteLine("[5] Tomato");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 5)
                        {
                            string[] cropOptions = { "Wheat", "Carrot", "Potato", "Turnip", "Tomato" };
                            charaDetails.StarterCrop = cropOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 14: Companion Animal
                Console.WriteLine("\nChoose your starter companion animal:");
                Console.WriteLine("[1] Dog");
                Console.WriteLine("[2] Cat");
                Console.WriteLine("[3] Chick");
                Console.WriteLine("[4] Rabbit");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4)
                        {
                            string[] animalOptions = { "Dog", "Cat", "Chick", "Rabbit" };
                            charaDetails.CompanionAnimal = animalOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 15: Voice Type
                Console.WriteLine("\nSelect a voice type:");
                Console.WriteLine("[1] Soft");
                Console.WriteLine("[2] Energetic");
                Console.WriteLine("[3] Calm");
                Console.WriteLine("[4] Deep");
                Console.WriteLine("[5] Mute");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 5)
                        {
                            string[] voiceOptions = { "Soft", "Energetic", "Calm", "Deep", "Mute" };
                            charaDetails.VoiceType = voiceOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 16: Walking Style
                Console.WriteLine("\nPick your walking animation style:");
                Console.WriteLine("[1] Normal");
                Console.WriteLine("[2] Bouncy");
                Console.WriteLine("[3] Relaxed");
                Console.WriteLine("[4] Determined");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4)
                        {
                            string[] walkingOptions = { "Normal", "Bouncy", "Relaxed", "Determined" };
                            charaDetails.WalkingStyle = walkingOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 17: Dominant Hand
                Console.WriteLine("\nChoose your character's dominant hand:");
                Console.WriteLine("[1] Left");
                Console.WriteLine("[2] Right");
                Console.WriteLine("[3] Ambidextrous");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 3)
                        {
                            string[] handOptions = { "Left", "Right", "Ambidextrous" };
                            charaDetails.DominantHand = handOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }

                // Question 18: Backpack Style
                Console.WriteLine("\nSelect your bag/backpack style:");
                Console.WriteLine("[1] Leather Satchel");
                Console.WriteLine("[2] Canvas Pack");
                Console.WriteLine("[3] Field Bag");
                Console.WriteLine("[4] Small Backpack");

                while (true)
                {
                    try
                    {
                        Console.Write("Enter your choice: ");
                        input = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4)
                        {
                            string[] backpackOptions = { "Leather Satchel", "Canvas Pack", "Field Bag", "Small Backpack" };
                            charaDetails.BackpackStyle = backpackOptions[choice - 1];
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice! ");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }
            }

            public override void NewGameCharaStats()
            {
                // Question 19: Stat Allocation System
                Console.WriteLine("\n=== CHARACTER SKILL ALLOCATION ===");
                Console.WriteLine("Assign skill points to your character's abilities.");
                Console.WriteLine("You have 10 initial points to distribute among 7 skills.");
                Console.WriteLine("Maximum points per skill: 5\n");

                for (int i = 0; i < characterStats.Length; i++)
                {
                    Console.WriteLine($"Skill: {characterStats[i]} | Current Points: {baseNumberStats[i]}");
                }

                for (int i = 0; i < characterStats.Length; i++)
                {
                    while (true)
                    {
                        try
                        {
                            Console.Write($"\nAssign skill points to {characterStats[i]}: ");

                            if (int.TryParse(Console.ReadLine(), out int statAssign) &&
                                statAssign >= 0 &&
                                statAssign <= (basePoints - baseNumberStats[i]) &&
                                statAssign <= initialPoints)
                            {
                                baseNumberStats[i] += statAssign;
                                initialPoints -= statAssign;
                                Console.WriteLine($"Total points for {characterStats[i]}: {baseNumberStats[i]} | Points remaining: {initialPoints}");
                                break;
                            }
                            else
                            {
                                throw new InvalidInputException("Invalid Value! Check point limits.");
                            }
                        }
                        catch (InvalidInputException e)
                        {
                            Console.WriteLine($"Message: {e.Message}");
                        }
                    }

                    if (initialPoints == 0)
                    {
                        Console.WriteLine("\nAll points have been allocated!");
                        break;
                    }
                }
            }

            public override void NewGameBoolean()
            {
            // No. 20: Boolean Question 
            while (true)
                {
                    Console.WriteLine("\nWould you like your house theme to be modern?");
                    Console.WriteLine("[1] Yes");
                    Console.WriteLine("[2] No");
                    Console.Write("Enter your choice: ");
                    input = Console.ReadLine().ToLower();

                    try
                    {
                        if (string.IsNullOrWhiteSpace(input))
                        {
                            throw new InvalidInputException("Value cannot be whitespace!");
                        }

                        if (input == "1" || input == "yes")
                        {
                            hasModernTheme = true;
                            break;
                        }
                        else if (input == "2" || input == "no")
                        {
                            hasModernTheme = false;
                            break;
                        }
                        else
                        {
                            throw new InvalidInputException("Wrong Input, Try again!");
                        }
                    }
                    catch (InvalidInputException e)
                    {
                        Console.WriteLine($"Message: {e.Message}");
                    }
                }
            }
            public override void UserCharacterAppearance()
            {
                Console.WriteLine("\n===============================================");
                Console.WriteLine("    YOUR CHARACTER CUSTOMIZATION SUMMARY");
                Console.WriteLine("===============================================\n");

                Console.WriteLine($"Name: {charaDetails.Name}");
                Console.WriteLine($"Gender: {charaDetails.Gender}");
                Console.WriteLine($"Body Type: {charaDetails.BodyType}");
                Console.WriteLine($"Skin Tone: {charaDetails.SkinTone}");
                Console.WriteLine($"Hairstyle: {charaDetails.HairStyle}");
                Console.WriteLine($"Hair Color: {charaDetails.HairColor}");
                Console.WriteLine($"Eye Color: {charaDetails.EyeColor}");
                Console.WriteLine($"Facial Detail: {charaDetails.FacialDetail}");
                Console.WriteLine($"Outfit Style: {charaDetails.OutfitStyle}");
                Console.WriteLine($"Footwear: {charaDetails.Footwear}");
                Console.WriteLine($"Tool Set Design: {charaDetails.ToolSetDesign}");
                Console.WriteLine($"Farm Layout: {charaDetails.FarmLayout}");
                Console.WriteLine($"Starter Crop: {charaDetails.StarterCrop}");
                Console.WriteLine($"Companion Animal: {charaDetails.CompanionAnimal}");
                Console.WriteLine($"Voice Type: {charaDetails.VoiceType}");
                Console.WriteLine($"Walking Style: {charaDetails.WalkingStyle}");
                Console.WriteLine($"Dominant Hand: {charaDetails.DominantHand}");
                Console.WriteLine($"Backpack Style: {charaDetails.BackpackStyle}");
                Console.WriteLine($"\nModern House Theme?: {hasModernTheme}");

                Console.WriteLine("\n--- Character Skills ---");
                for (int i = 0; i < characterStats.Length; i++)
                {
                    Console.WriteLine($"{characterStats[i]}: {baseNumberStats[i]}");
                }
                Console.WriteLine($"Points Remaining: {initialPoints}");

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();

                string response = string.Empty;
                while (response != "1" && response != "2")
                {
                    Console.WriteLine("\nChoose an option:");
                    Console.WriteLine("[1] Main Menu");
                    Console.WriteLine("[2] Exit the Game");
                    response = Console.ReadLine().Trim();

                    if (response == "1")
                    {
                        Database();
                        Console.Clear();
                        MainMenu.Main(new string[] { });
                        return;
                    }
                    else if (response == "2")
                    {
                        Database();
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input! ");
                    }
                }
            }
            public void Database()
            {
                SqlConnection sqlConnection;
                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
AttachDbFilename=C:\Users\Ryzen 7\source\repos\Bluebird Meadows\Database1.mdf;
Integrated Security=True;";

                try
                {
                    sqlConnection = new SqlConnection(connectionString);
                    sqlConnection.Open();

                    string insertQuery = @"
                    INSERT INTO CharacterCustomization 
                    (Name, Gender, BodyType, SkinTone, HairStyle, HairColor, EyeColor, FacialDetail, 
                    OutfitStyle, Footwear, ToolSetDesign, FarmLayout, StarterCrop, CompanionAnimal, 
                    VoiceType, WalkingStyle, DominantHand, BackpackStyle, hasModernTheme, 
                    FarmingStat, ForagingStat, FishingStat, MiningStat, CombatStat, CookingStat, SocialStat) 
                    VALUES 
                    (@name, @gender, @bodyType, @skinTone, @hairStyle, @hairColor, @eyeColor, @facialDetail, 
                    @outfitStyle, @footwear, @toolSetDesign, @farmLayout, @starterCrop, @companionAnimal, 
                    @voiceType, @walkingStyle, @dominantHand, @backpackStyle, @hasModernTheme, 
                    @farming, @foraging, @fishing, @mining, @combat, @cooking, @social)";

                    SqlCommand insertCommand = new SqlCommand(insertQuery, sqlConnection);
                    insertCommand.Parameters.AddWithValue("@name", charaDetails.Name);
                    insertCommand.Parameters.AddWithValue("@gender", charaDetails.Gender);
                    insertCommand.Parameters.AddWithValue("@bodyType", charaDetails.BodyType);
                    insertCommand.Parameters.AddWithValue("@skinTone", charaDetails.SkinTone);
                    insertCommand.Parameters.AddWithValue("@hairStyle", charaDetails.HairStyle);
                    insertCommand.Parameters.AddWithValue("@hairColor", charaDetails.HairColor);
                    insertCommand.Parameters.AddWithValue("@eyeColor", charaDetails.EyeColor);
                    insertCommand.Parameters.AddWithValue("@facialDetail", charaDetails.FacialDetail);
                    insertCommand.Parameters.AddWithValue("@outfitStyle", charaDetails.OutfitStyle);
                    insertCommand.Parameters.AddWithValue("@footwear", charaDetails.Footwear);
                    insertCommand.Parameters.AddWithValue("@toolSetDesign", charaDetails.ToolSetDesign);
                    insertCommand.Parameters.AddWithValue("@farmLayout", charaDetails.FarmLayout);
                    insertCommand.Parameters.AddWithValue("@starterCrop", charaDetails.StarterCrop);
                    insertCommand.Parameters.AddWithValue("@companionAnimal", charaDetails.CompanionAnimal);
                    insertCommand.Parameters.AddWithValue("@voiceType", charaDetails.VoiceType);
                    insertCommand.Parameters.AddWithValue("@walkingStyle", charaDetails.WalkingStyle);
                    insertCommand.Parameters.AddWithValue("@dominantHand", charaDetails.DominantHand);
                    insertCommand.Parameters.AddWithValue("@backpackStyle", charaDetails.BackpackStyle);
                    insertCommand.Parameters.AddWithValue("@farming", baseNumberStats[0]);
                    insertCommand.Parameters.AddWithValue("@foraging", baseNumberStats[1]);
                    insertCommand.Parameters.AddWithValue("@fishing", baseNumberStats[2]);
                    insertCommand.Parameters.AddWithValue("@mining", baseNumberStats[3]);
                    insertCommand.Parameters.AddWithValue("@combat", baseNumberStats[4]);
                    insertCommand.Parameters.AddWithValue("@cooking", baseNumberStats[5]);
                    insertCommand.Parameters.AddWithValue("@social", baseNumberStats[6]);
                    insertCommand.Parameters.AddWithValue("@hasModernTheme", hasModernTheme ? 1 : 0);

                    insertCommand.ExecuteNonQuery();
                    Console.WriteLine("Character has been Created!");
                    sqlConnection.Close();
                
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error: " + e.Message);
                }
            }
    }
}


