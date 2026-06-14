# Organizer

A small command-line utility built in C# that moves files by extension from the current directory into a folder you choose.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Usage

Run the program from the directory that contains the files you want to organize:

```bash
dotnet run
```

Or build and run the executable:

```bash
dotnet build -c Release
dotnet bin/Release/net10.0/Organizer
```

You will be prompted for:

1. **Extension** — the file type to move (without the dot), e.g. `pdf` or `jpg`
2. **Destination** — the full path to the folder where matching files should be moved

### Example

```
Which extension? pdf
Where to move? /home/user/Documents/PDFs
Moved report.pdf!
Moved invoice.pdf!
```

## Behavior

- Scans only the **current working directory** (not subdirectories)
- Moves every file matching `*.{extension}`
- Skips the operation if no matching files are found
- Validates that the destination path exists before moving anything
- Reports success or failure for each file individually

