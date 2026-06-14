// Organizer deluxe edition - C# Test

Console.Write("Which extension? ");
string? extension = Console.ReadLine();

if (extension is null) return;

var currentDirectory = Directory.GetCurrentDirectory();

var files = FindFiles(currentDirectory, extension);

if (!files.Any())
{
    Console.WriteLine("No files found");
    return;
}

Console.Write("Where to move? ");

var destinationDirectory = Console.ReadLine();

if (!Directory.Exists(destinationDirectory) || destinationDirectory is null)
{
    Console.WriteLine("This path does not exists!");
    return;
}

foreach (string file in files)
{
    string fileName = Path.GetFileName(file);
    var destination = Path.Combine(destinationDirectory, fileName);
    try
    {
        File.Move(file, destination);
        Console.WriteLine($"Moved {fileName}!");
    }
    catch (Exception e)
    {
        Console.WriteLine($"Failed to move {fileName}!: {e.Message}");
    }

}

static IEnumerable<string> FindFiles(string directory, string extension)
{
    return Directory.EnumerateFiles(directory, $"*.{extension}", SearchOption.TopDirectoryOnly);
}