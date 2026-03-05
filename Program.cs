using NLog;
using System.Reflection;
using System.Text.Json;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger using the config file
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

// deserialize mario json from file into List<Mario>
string marioFileName = "mario.json";
List<Mario> marios = [];

// check if file exists before trying to read it
if (File.Exists(marioFileName))
{
    marios = JsonSerializer.Deserialize<List<Mario>>(File.ReadAllText(marioFileName))!;
    logger.Info($"File deserialized {marioFileName}");
}

do
{
    // display choices to user
    Console.WriteLine("1) Display Mario Characters");
    Console.WriteLine("2) Add Mario Character");
    Console.WriteLine("3) Remove Mario Character");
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