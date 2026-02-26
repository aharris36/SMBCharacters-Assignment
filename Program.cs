using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

Console.WriteLine("Hello World!");

string file = "Mario.csv";
if (!File.Exists(file))
{
    logger.Error("File does not exist: {File}", file);
}
else
{
    //parallel lists of character details
    List<Character> characters = [];
    try
    {
        StreamReader sr = new(file);
        // first line contains column headers
        sr.ReadLine();
        while (!sr.EndOfStream)
        {
            string? line = sr.ReadLine();
            if (line is not null)
            {
                Character character = new();
                // character details are separated with comma(,)
                string[] characterDetails = line.Split(',');
                character.Id = UInt64.Parse(characterDetails[0]);
                character.Name = characterDetails[1];
                character.Description = characterDetails[2];
                character.Species = characterDetails[3];
                character.FirstAppearance = characterDetails[4];
                character.YearCreated = characterDetails[5];
            }
        }
        sr.Close();
    }
    catch (Exception ex)
    {
        logger.Error(ex.Message);
    }
    string? choice;
    do
    {
        // display choices to user
        Console.WriteLine("1) Add Character");
        Console.WriteLine("2) Display All Characters");
        Console.WriteLine("Enter to quit");

        // input selection
        choice = Console.ReadLine();
        logger.Info("User choice: {Choice}", choice);

        if (choice == "1")
        {
            Console.WriteLine("To be refactord!");
            /*
            // Add Character
            Console.WriteLine("Enter new character name: ");
            string? Name = Console.ReadLine();
            if (!string.IsNullOrEmpty(Name)){
                // check for duplicate name
                List<string> LowerCaseNames = Names.ConvertAll(n => n.ToLower());
                if (LowerCaseNames.Contains(Name.ToLower()))
                {
                    logger.Info($"Duplicate name {Name}");
                }
                else
                {
                    // generate id - use max value in Ids + 1
                    UInt64 Id = Ids.Max() + 1;
                    Console.WriteLine("Enter description:");
                    string? Description = Console.ReadLine();
                    Console.WriteLine("Enter species:");
                    string? newSpecies = Console.ReadLine();
                    if (string.IsNullOrEmpty(newSpecies)){
                        logger.Error("You must enter a species");
                    }
                    else{
                        Console.WriteLine("Enter the game the character first appeared:");
                        string? FirstAppearance = Console.ReadLine();
                        Console.WriteLine("Enter year this character was created:");
                        string? YearCreated = Console.ReadLine();
                        if (string.IsNullOrEmpty(YearCreated)){
                                logger.Info("No year entered, assuming current.");
                                YearCreated = "2026";
                        }
                        // create file from data
                        StreamWriter sw = new(file, true);
                        sw.WriteLine($"{Id},{Name},{Description},{newSpecies},{FirstAppearance},{YearCreated}");
                        sw.Close();
                        // add new character details to Lists
                        Ids.Add(Id);
                        Names.Add(Name);
                        Descriptions.Add(Description);
                        Species.Add(newSpecies);
                        FirstAppearances.Add(FirstAppearance);
                        YearsCreated.Add(YearCreated);
                        // log transaction
                        logger.Info($"Character id {Id} added");
                    }
                }
            } else {
                logger.Error("You must enter a name");
            }
            */
        }
        else if (choice == "2")
        {
            Console.WriteLine("To be refactord!");
            /*
            // Display All Characters
            // loop thru Lists
            for (int i = 0; i < Ids.Count; i++)
            {
                // display character details
                Console.WriteLine($"Id: {Ids[i]}");
                Console.WriteLine($"Name: {Names[i]}");
                Console.WriteLine($"Description: {Descriptions[i]}");
                Console.WriteLine($"Species: {Species[i]}");
                Console.WriteLine($"First Appearance: {FirstAppearances[i]}");
                Console.WriteLine($"Year Created: {YearsCreated[i]}");
                Console.WriteLine();
            }
            */
        }
    } while (choice == "1" || choice == "2");
}

logger.Info("Program ended");
