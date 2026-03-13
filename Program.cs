using NLog;
using System.Reflection;
using System.Text.Json;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger using the config file
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

// deserialize mario, donkey kong, and street fighter json from file into List<Character>
string marioFileName = "mario.json";
List<Mario> marios = [];

// check if file exists before trying to read it
if (File.Exists(marioFileName))
{
    marios = JsonSerializer.Deserialize<List<Mario>>(File.ReadAllText(marioFileName))!;
    logger.Info($"File deserialized {marioFileName}");
}
string donkeyKongFileName = "dk.json";
List<DonkeyKong> donkeyKongs = [];

// check if file exists before trying to read it
if (File.Exists(donkeyKongFileName))
{
    donkeyKongs = JsonSerializer.Deserialize<List<DonkeyKong>>(File.ReadAllText(donkeyKongFileName))!;
    logger.Info($"File deserialized {donkeyKongFileName}");
}
string streetFighterFileName = "sf2.json";
List<StreetFighter> streetFighters = [];

// check if file exists before trying to read it
if (File.Exists(streetFighterFileName))
{
    streetFighters = JsonSerializer.Deserialize<List<StreetFighter>>(File.ReadAllText(streetFighterFileName))!;
    logger.Info($"File deserialized {streetFighterFileName}");
}


do
{
    // display choices to user
    Console.WriteLine("1) Display Mario Characters");
    Console.WriteLine("2) Add Mario Character");
    Console.WriteLine("3) Remove Mario Character");
    Console.WriteLine("10) Edit Mario Character");
    Console.WriteLine("====================================");
    Console.WriteLine("4) Display Donkey Kong Characters");
    Console.WriteLine("5) Add Donkey Kong Character");
    Console.WriteLine("6) Remove Donkey Kong Character");
    Console.WriteLine("11) Edit Donkey Kong Character");
    Console.WriteLine("====================================");
    Console.WriteLine("7) Display Street Fighter Characters");
    Console.WriteLine("8) Add Street Fighter Character");
    Console.WriteLine("9) Remove Street Fighter Character");
    Console.WriteLine("12) Edit Street Fighter Character");
    Console.WriteLine("====================================");
    Console.WriteLine("Enter to quit");

    // input selection
    string? choice = Console.ReadLine();
    logger.Info("User choice: {Choice}", choice);

    if (choice == "1")
    {
        // Display Mario Characters
        foreach (var c in marios)
        {
            Console.WriteLine(c.Display());
        }
    }
    else if (choice == "2")
    {
        // Add Mario Character

        // Generate unique Id (1 if empty, otherwise max + 1)
        Mario mario = new()
        {
            Id = marios.Count == 0 ? 1 : marios.Max(c => c.Id) + 1
        };

        // prompt user for character details
        InputCharacter(mario);

        // Add Character to list
        marios.Add(mario);

        // save updated list to file
        File.WriteAllText(marioFileName, JsonSerializer.Serialize(marios));

        logger.Info($"Character added: {mario.Name}");
    }
    else if (choice == "3")
    {
        // Remove Mario Character
        Console.WriteLine("Enter the Id of the character to remove:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            // find character by Id
            Mario? character = marios.FirstOrDefault(c => c.Id == Id);

            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                // remove character from list
                marios.Remove(character);

                // save updated list to file
                File.WriteAllText(marioFileName, JsonSerializer.Serialize(marios));

                logger.Info($"Character Id {Id} removed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    } else if (choice == "4")
    {
        // Display Donkey Kong Characters
        foreach (var c in donkeyKongs)
        {
            Console.WriteLine(c.Display());
        }
    } else if (choice == "5")
    {
        // Add Donkey Kong Character

        // Generate unique Id (1 if empty, otherwise max + 1)
        DonkeyKong dk = new()
        {
            Id = donkeyKongs.Count == 0 ? 1 : donkeyKongs.Max(c => c.Id) + 1
        };

        // prompt user for character details
        InputCharacter(dk);

        // Add Character to list
        donkeyKongs.Add(dk);

        // save updated list to file
        File.WriteAllText(donkeyKongFileName, JsonSerializer.Serialize(donkeyKongs));

        logger.Info($"DK character added: {dk.Name}");
    } else if (choice == "6")
    {
        // Remove Donkey Kong Character
        Console.WriteLine("Enter the Id of the character to remove:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            // find character by Id
            DonkeyKong? character = donkeyKongs.FirstOrDefault(c => c.Id == Id);

            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                // remove character from list
                donkeyKongs.Remove(character);

                // save updated list to file
                File.WriteAllText(donkeyKongFileName, JsonSerializer.Serialize(donkeyKongs));

                logger.Info($"Character Id {Id} removed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    } else if (choice == "7")
    {
        // Display Street Fighter Characters
        foreach (var c in streetFighters)
        {
            Console.WriteLine(c.Display());
        }
    } else if (choice == "8")
    {
        // Add Street Fighter Character

        // Generate unique Id (1 if empty, otherwise max + 1)
        StreetFighter sf = new()
        {
            Id = streetFighters.Count == 0 ? 1 : streetFighters.Max(c => c.Id) + 1
        };

        // prompt user for character details
        InputCharacter(sf);

        // Add Character to list
        streetFighters.Add(sf);

        // save updated list to file
        File.WriteAllText(streetFighterFileName, JsonSerializer.Serialize(streetFighters));

        logger.Info($"SF character added: {sf.Name}");
    } else if (choice == "9")
    {
        // Remove Street Fighter Character
        Console.WriteLine("Enter the Id of the character to remove:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            // find character by Id
            StreetFighter? character = streetFighters.FirstOrDefault(c => c.Id == Id);

            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                // remove character from list
                streetFighters.Remove(character);

                // save updated list to file
                File.WriteAllText(streetFighterFileName, JsonSerializer.Serialize(streetFighters));

                logger.Info($"Character Id {Id} removed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    } else if (choice == "10")
    {
        // Edit Mario Character
        Console.WriteLine("Enter the Id of the character to edit:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            // Find the index of the character to edit
            int index = marios.FindIndex(c => c.Id == Id);

            if (index == -1)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                // Get the character to edit
                Mario character = marios[index];

                Console.WriteLine("Editing character. Leave field blank to keep current value.");

                // Re-use InputCharacter method to update character details
                InputCharacter(character);

                // save updated list to file
                File.WriteAllText(marioFileName, JsonSerializer.Serialize(marios));

                logger.Info($"Character Id {Id} edited");
        }
        
     }
    } else if (choice == "11")
    {
        // Edit Donkey Kong Character
        Console.WriteLine("Enter the Id of the character to edit:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            // Find the index of the character to edit
            int index = donkeyKongs.FindIndex(c => c.Id == Id);

            if (index == -1)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                // Get the character to edit
                DonkeyKong character = donkeyKongs[index];

                Console.WriteLine("Editing character. Leave field blank to keep current value.");

                // Re-use InputCharacter method to update character details
                InputCharacter(character);

                // save updated list to file
                File.WriteAllText(donkeyKongFileName, JsonSerializer.Serialize(donkeyKongs));

                logger.Info($"Character Id {Id} edited");
        }
        
     }
    } else if (choice == "12")
{
    // Edit Street Fighter Character
    Console.WriteLine("Enter the Id of the character to edit:");

    if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
    {
        // Find the index of the character
        int index = streetFighters.FindIndex(c => c.Id == Id);

        if (index == -1)
        {
            logger.Error($"Character Id {Id} not found");
        }
        else
        {
            // Get the character
            StreetFighter character = streetFighters[index];

            Console.WriteLine("Editing character. Leave fields blank to keep current values.");

            // Re-use InputCharacter to update fields
            InputCharacter(character);

            // Save updated list
            File.WriteAllText(streetFighterFileName, JsonSerializer.Serialize(streetFighters));

            logger.Info($"SF Character Id {Id} edited");
        }
    }
    else
    {
        logger.Error("Invalid Id");
    }
}
    else if (string.IsNullOrEmpty(choice))
    {
        // exit loop if user presses Enter
        break;
    }
    else
    {
        logger.Info("Invalid choice");
    }

} while (true);

logger.Info("Program ended");


// method to prompt user for property values of a Character
static void InputCharacter(Character character)
{
    Type type = character.GetType();
    PropertyInfo[] properties = type.GetProperties();

    // skip Id property (auto-generated)
    var props = properties.Where(p => p.Name != "Id");

    foreach (PropertyInfo prop in props)
    {
        if (prop.PropertyType == typeof(string))
        {
            // prompt for string properties
            Console.WriteLine($"Enter {prop.Name}:");
            prop.SetValue(character, Console.ReadLine());
        }
        else if (prop.PropertyType == typeof(List<string>))
        {
            // prompt for list<string> properties
            List<string> list = [];

            do
            {
                Console.WriteLine($"Enter {prop.Name} or (enter) to quit:");
                string response = Console.ReadLine()!;

                if (string.IsNullOrEmpty(response))
                {
                    break;
                }

                list.Add(response);

            } while (true);

            prop.SetValue(character, list);
        }
    }
}
