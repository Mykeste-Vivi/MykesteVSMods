using Mono.Cecil;

// Super lite version of the instructiosns
//   dotnet run -- "<1>" "<2>" "<3>" "<4>" "<5>" "<6>"
//   1: the mod's original DLL
//   2: where to save the fixed DLL
//   3: your Vintage Story install folder
//   4: full class name that owns the member
//   5: old member name
//   6: new member name
// Just read the Instructions.md

if (args.Length != 6)
{
    Console.WriteLine("Usage: <input dll> <output dll> <Vintage Story folder> <full type name> <old member> <new member>");
    return;
}

// The six values as listed above, 
string input = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]), game = args[2];
string typeName = args[3], oldName = args[4], newName = args[5];

// What folders to search for game and other DLLs.
var resolver = new DefaultAssemblyResolver();
foreach (var dir in new[] { game, Path.Combine(game, "Lib"), Path.Combine(game, "Mods"), Path.GetDirectoryName(input)! })
    resolver.AddSearchDirectory(dir);

// Open the mod DLL
using var module = ModuleDefinition.ReadModule(input, new ReaderParameters { AssemblyResolver = resolver });
int count = 0;

// Check every instruction in every method of every class
foreach (var type in module.GetTypes())
foreach (var method in type.Methods.Where(m => m.HasBody))
foreach (var instruction in method.Body.Instructions)
{
    // Matches fields and non-generic methods
    if (instruction.Operand is MemberReference member
        && member is FieldReference or MethodReference
        && member.Name == oldName
        && member.DeclaringType?.FullName == typeName)
    {
        member.Name = newName;
        count++;
        Console.WriteLine($"Fixed: {type.FullName}.{method.Name}");
    }
}

// If thers no matches, check 4 and 5
if (count == 0)
{
    Console.WriteLine("No matches; nothing written.");
    return;
}

// Saves the patchd dll
module.Write(output);
Console.WriteLine($"{count} instruction(s) changed. Saved {output}");
