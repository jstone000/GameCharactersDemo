using NLog;
using System.Reflection;
using System.Text.Json;

string path = Directory.GetCurrentDirectory() + "//nlog.config";

// Load NLog configuration and create logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();
logger.Info("Program started");

// File paths for JSON storage
string marioFileName = "mario.json";
string donkeyKongFileName = "dk.json";
string streetFighterFileName = "sf2.json";

// Lists that hold all characters in memory
List<Mario> marios = [];
List<DonkeyKong> donkeyKongs = [];
List<StreetFighter> streetFighters = [];

// Load existing Mario data
if (File.Exists(marioFileName))
{
    marios = JsonSerializer.Deserialize<List<Mario>>(File.ReadAllText(marioFileName))!;
    logger.Info($"File deserialized {marioFileName}");
}

// Load existing Donkey Kong data
if (File.Exists(donkeyKongFileName))
{
    donkeyKongs = JsonSerializer.Deserialize<List<DonkeyKong>>(File.ReadAllText(donkeyKongFileName))!;
    logger.Info($"File deserialized {donkeyKongFileName}");
}

// Load existing Street Fighter data
if (File.Exists(streetFighterFileName))
{
    streetFighters = JsonSerializer.Deserialize<List<StreetFighter>>(File.ReadAllText(streetFighterFileName))!;
    logger.Info($"File deserialized {streetFighterFileName}");
}


// Main program loop
do
{
    // Display menu options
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

    // Read user choice
    string? choice = Console.ReadLine();
    logger.Info("User choice: {Choice}", choice);


    // ============================
    // MARIO OPTIONS
    // ============================

    if (choice == "1")
    {
        // Display all Mario characters
        foreach (var c in marios)
        {
            Console.WriteLine(c.Display());
        }
    }
    else if (choice == "2")
    {
        // Create new Mario with unique Id
        Mario mario = new()
        {
            Id = marios.Count == 0 ? 1 : marios.Max(c => c.Id) + 1
        };

        // Ask user for character details
        InputCharacter(mario);

        // Add and save
        marios.Add(mario);
        File.WriteAllText(marioFileName, JsonSerializer.Serialize(marios));

        logger.Info($"Character added: {mario.Name}");
    }
    else if (choice == "3")
    {
        // Remove Mario by Id
        Console.WriteLine("Enter the Id of the character to remove:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            Mario? character = marios.FirstOrDefault(c => c.Id == Id);

            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                marios.Remove(character);
                File.WriteAllText(marioFileName, JsonSerializer.Serialize(marios));
                logger.Info($"Character Id {Id} removed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }
    else if (choice == "10")
    {
        // Edit Mario character
        Console.WriteLine("Enter the Id of the character to edit:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            int index = marios.FindIndex(c => c.Id == Id);

            if (index == -1)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                Mario character = marios[index];

                Console.WriteLine("Editing character. Leave fields blank to keep current values.");

                // Reuse InputCharacter to update fields
                InputCharacter(character);

                // Save changes
                File.WriteAllText(marioFileName, JsonSerializer.Serialize(marios));
                logger.Info($"Character Id {Id} edited");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }


    // ============================
    // DONKEY KONG OPTIONS
    // ============================

    else if (choice == "4")
    {
        // Display DK characters
        foreach (var c in donkeyKongs)
        {
            Console.WriteLine(c.Display());
        }
    }
    else if (choice == "5")
    {
        // Add DK character
        DonkeyKong dk = new()
        {
            Id = donkeyKongs.Count == 0 ? 1 : donkeyKongs.Max(c => c.Id) + 1
        };

        InputCharacter(dk);
        donkeyKongs.Add(dk);
        File.WriteAllText(donkeyKongFileName, JsonSerializer.Serialize(donkeyKongs));

        logger.Info($"DK character added: {dk.Name}");
    }
    else if (choice == "6")
    {
        // Remove DK character
        Console.WriteLine("Enter the Id of the character to remove:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            DonkeyKong? character = donkeyKongs.FirstOrDefault(c => c.Id == Id);

            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                donkeyKongs.Remove(character);
                File.WriteAllText(donkeyKongFileName, JsonSerializer.Serialize(donkeyKongs));
                logger.Info($"Character Id {Id} removed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }
    else if (choice == "11")
    {
        // Edit DK character
        Console.WriteLine("Enter the Id of the character to edit:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            int index = donkeyKongs.FindIndex(c => c.Id == Id);

            if (index == -1)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                DonkeyKong character = donkeyKongs[index];

                Console.WriteLine("Editing character. Leave fields blank to keep current values.");

                InputCharacter(character);

                File.WriteAllText(donkeyKongFileName, JsonSerializer.Serialize(donkeyKongs));
                logger.Info($"DK Character Id {Id} edited");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }


    // ============================
    // STREET FIGHTER OPTIONS
    // ============================

    else if (choice == "7")
    {
        // Display SF characters
        foreach (var c in streetFighters)
        {
            Console.WriteLine(c.Display());
        }
    }
    else if (choice == "8")
    {
        // Add SF character
        StreetFighter sf = new()
        {
            Id = streetFighters.Count == 0 ? 1 : streetFighters.Max(c => c.Id) + 1
        };

        InputCharacter(sf);
        streetFighters.Add(sf);
        File.WriteAllText(streetFighterFileName, JsonSerializer.Serialize(streetFighters));

        logger.Info($"SF character added: {sf.Name}");
    }
    else if (choice == "9")
    {
        // Remove SF character
        Console.WriteLine("Enter the Id of the character to remove:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            StreetFighter? character = streetFighters.FirstOrDefault(c => c.Id == Id);

            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                streetFighters.Remove(character);
                File.WriteAllText(streetFighterFileName, JsonSerializer.Serialize(streetFighters));
                logger.Info($"Character Id {Id} removed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }
    else if (choice == "12")
    {
        // Edit SF character
        Console.WriteLine("Enter the Id of the character to edit:");

        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            int index = streetFighters.FindIndex(c => c.Id == Id);

            if (index == -1)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                StreetFighter character = streetFighters[index];

                Console.WriteLine("Editing character. Leave fields blank to keep current values.");

                InputCharacter(character);

                File.WriteAllText(streetFighterFileName, JsonSerializer.Serialize(streetFighters));
                logger.Info($"SF Character Id {Id} edited");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }


    // Quit program
    else if (string.IsNullOrEmpty(choice))
    {
        break;
    }
    else
    {
        logger.Info("Invalid choice");
    }

} while (true);

logger.Info("Program ended");


// ============================
// INPUT CHARACTER METHOD
// ============================

// Prompts user for each editable property.
// Blank input keeps the existing value (important for editing).
static void InputCharacter(Character character)
{
    Type type = character.GetType();
    PropertyInfo[] properties = type.GetProperties();

    // Skip Id because it is auto-generated
    var props = properties.Where(p => p.Name != "Id");

    foreach (PropertyInfo prop in props)
    {
        // Handle string properties
        if (prop.PropertyType == typeof(string))
        {
            string currentValue = (string?)prop.GetValue(character) ?? "";
            Console.WriteLine($"Enter {prop.Name} (current: {currentValue}):");

            string? input = Console.ReadLine();

            // Only update if user typed something
            if (!string.IsNullOrEmpty(input))
            {
                prop.SetValue(character, input);
            }
        }
        // Handle List<string> properties
        else if (prop.PropertyType == typeof(List<string>))
        {
            List<string> currentList = (List<string>)prop.GetValue(character)!;

            Console.WriteLine($"Editing {prop.Name}. Current values: {string.Join(", ", currentList)}");
            Console.WriteLine("Press Enter immediately to keep the current list.");
            Console.WriteLine("Or enter new values one at a time:");

            List<string> newList = [];

            while (true)
            {
                Console.Write($"{prop.Name} item (Enter to finish): ");
                string? input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                {
                    break;
                }

                newList.Add(input);
            }

            // Only replace list if user entered new items
            if (newList.Count > 0)
            {
                prop.SetValue(character, newList);
            }
        }
    }
}