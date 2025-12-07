using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GameTaskPerformanceNamespace;

public class LoadGameClass
{
    string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
AttachDbFilename=C:\Users\Ryzen 7\source\repos\Bluebird Meadows\Database1.mdf;
Integrated Security=True;";

    public void LoadGamePrompt()
    {
        try
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== LOAD GAME MENU ===");
                Console.WriteLine("[1] View specific character");
                Console.WriteLine("[2] View all characters");
                Console.WriteLine("[3] Delete character");
                Console.WriteLine("[4] Main Menu");
                Console.WriteLine("[5] Exit");
                Console.Write("\nEnter your choice: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input cannot be empty. Press Enter to try again.");
                    Console.ReadLine();
                    continue;
                }

                if (input == "1")
                {
                    LoadCharacter();
                }
                else if (input == "2")
                {
                    ViewAllCharacters();
                }
                else if (input == "3")
                {
                    DeleteCharacter();
                }
                else if (input == "4")
                {
                    Console.Clear();
                    MainMenu.Main(new string[] { });
                    return;
                }
                else if (input == "5")
                {
                    Console.WriteLine("Exiting...");
                    Environment.Exit(0);
                }
                else
                {
                    Console.WriteLine("Invalid input. Press Enter to try again.");
                    Console.ReadLine();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.ReadLine();
        }
    }

    public void LoadCharacter()
    {
        Console.Clear();
        string[] characters = GetSavedCharacters();

        if (characters.Length == 0)
        {
            Console.WriteLine("No characters found. Press Enter to return.");
            Console.ReadLine();
            return;
        }

        DisplayCharacterList(characters);

        Console.Write("\nEnter the number of the character to load: ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int index) && index > 0 && index <= characters.Length)
        {
            Console.WriteLine($"\nLoading data for {characters[index - 1]}...");
            System.Threading.Thread.Sleep(1000);
            DisplayCharacterDetails(characters[index - 1]);
        }
        else
        {
            Console.WriteLine("Invalid selection. Press Enter to return.");
            Console.ReadLine();
        }
    }

    public string[] GetSavedCharacters()
    {
        var characters = new System.Collections.Generic.List<string>();

        using (SqlConnection sqlConnection = new SqlConnection(connectionString))
        {
            sqlConnection.Open();
            string query = "SELECT Name FROM CharacterCustomization";
            using (SqlCommand command = new SqlCommand(query, sqlConnection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        characters.Add(reader["Name"].ToString());
                    }
                }
            }
        }

        return characters.ToArray();
    }

    private void DisplayCharacterList(string[] characters)
    {
        Console.WriteLine("\n=== SAVED CHARACTERS ===");
        for (int i = 0; i < characters.Length; i++)
        {
            Console.WriteLine($"[{i + 1}] {characters[i]}");
        }
    }

    private void DisplayCharacterDetails(string characterName)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            try
            {
                conn.Open();
                string query = "SELECT * FROM CharacterCustomization WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", characterName);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Console.Clear();
                    Console.WriteLine("\n===============================================");
                    Console.WriteLine("           CHARACTER DETAILS");
                    Console.WriteLine("===============================================\n");

                    Console.WriteLine($"Name: {reader["Name"]}");
                    Console.WriteLine($"Gender: {reader["Gender"]}");
                    Console.WriteLine($"Body Type: {reader["BodyType"]}");
                    Console.WriteLine($"Skin Tone: {reader["SkinTone"]}");
                    Console.WriteLine($"Hairstyle: {reader["HairStyle"]}");
                    Console.WriteLine($"Hair Color: {reader["HairColor"]}");
                    Console.WriteLine($"Eye Color: {reader["EyeColor"]}");
                    Console.WriteLine($"Facial Detail: {reader["FacialDetail"]}");
                    Console.WriteLine($"Outfit Style: {reader["OutfitStyle"]}");
                    Console.WriteLine($"Footwear: {reader["Footwear"]}");
                    Console.WriteLine($"Tool Set Design: {reader["ToolSetDesign"]}");
                    Console.WriteLine($"Farm Layout: {reader["FarmLayout"]}");
                    Console.WriteLine($"Starter Crop: {reader["StarterCrop"]}");
                    Console.WriteLine($"Companion Animal: {reader["CompanionAnimal"]}");
                    Console.WriteLine($"Voice Type: {reader["VoiceType"]}");
                    Console.WriteLine($"Walking Style: {reader["WalkingStyle"]}");
                    Console.WriteLine($"Dominant Hand: {reader["DominantHand"]}");
                    Console.WriteLine($"Backpack Style: {reader["BackpackStyle"]}");

                    bool hasModernTheme = Convert.ToBoolean(reader["hasModernTheme"]);
                    Console.WriteLine($"Modern House Theme?: {hasModernTheme}");

                    Console.WriteLine("\n--- Character Skills ---");
                    Console.WriteLine($"Farming: {reader["FarmingStat"]}");
                    Console.WriteLine($"Foraging: {reader["ForagingStat"]}");
                    Console.WriteLine($"Fishing: {reader["FishingStat"]}");
                    Console.WriteLine($"Mining: {reader["MiningStat"]}");
                    Console.WriteLine($"Combat: {reader["CombatStat"]}");
                    Console.WriteLine($"Cooking: {reader["CookingStat"]}");
                    Console.WriteLine($"Social: {reader["SocialStat"]}");

                    Console.WriteLine($"\nCreated: {reader["CreatedDate"]}");
                }
                else
                {
                    Console.WriteLine("Character not found!");
                }
                reader.Close();

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading character details: {ex.Message}");
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    public void ViewAllCharacters()
    {
        Console.Clear();
        Console.WriteLine("\n=== ALL SAVED CHARACTERS ===\n");

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            try
            {
                conn.Open();
                string query = @"SELECT Id, Name, Gender, BodyType, CreatedDate 
                                FROM CharacterCustomization 
                                ORDER BY CreatedDate DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                int count = 0;
                while (reader.Read())
                {
                    count++;
                    Console.WriteLine($"[{count}] {reader["Name"]} | Gender: {reader["Gender"]} | Body: {reader["BodyType"]} | Created: {reader["CreatedDate"]}");
                }
                reader.Close();

                if (count == 0)
                {
                    Console.WriteLine("No characters found.");
                }
                else
                {
                    Console.WriteLine($"\nTotal Characters: {count}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error viewing characters: {ex.Message}");
            }
        }

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

    public void DeleteCharacter()
    {
        Console.Clear();
        string[] characters = GetSavedCharacters();

        if (characters.Length == 0)
        {
            Console.WriteLine("No characters to delete. Press Enter to return.");
            Console.ReadLine();
            return;
        }

        DisplayCharacterList(characters);

        Console.Write("\nEnter the number of the character to DELETE: ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int index) && index > 0 && index <= characters.Length)
        {
            string characterName = characters[index - 1];

            Console.Write($"\nAre you sure you want to DELETE '{characterName}'? (yes/no): ");
            string confirm = Console.ReadLine().ToLower();

            if (confirm == "yes" || confirm == "y")
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM CharacterCustomization WHERE Name = @Name";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Name", characterName);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine($"\n✓ Character '{characterName}' deleted successfully!");
                        }
                        else
                        {
                            Console.WriteLine($"\n✗ Character '{characterName}' not found!");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\n✗ Error deleting character: {ex.Message}");
                    }
                }
            }
            else
            {
                Console.WriteLine("\nDeletion cancelled.");
            }
        }
        else
        {
            Console.WriteLine("Invalid selection.");
        }

        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}