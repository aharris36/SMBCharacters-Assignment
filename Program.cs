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
    //do basically everything
}

logger.Info("Program ended");
