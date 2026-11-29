using VAS.Workspace;
using VAS.Search;
using VAS.Runtime;
using VAS.IR;

Console.WriteLine("VAS Runner - Starting...");

var workspace = new VAS.Workspace.Workspace();

// Demonstrate CONTEXT OPEN concept
Console.WriteLine("VAS Workspace Experience Architecture");
Console.WriteLine("--------------------------");

// List available perspectives - Architecture is a single IPerspective, not a collection
Console.WriteLine($"Perspective: {VAS.Workspace.StandardPerspectives.Architecture.Name} - {VAS.Workspace.StandardPerspectives.Architecture.Description}");

// List available toolsets (via workspace toolset manager)
Console.WriteLine("\nAvailable Toolsets:");
foreach (var ts in workspace.ToolsetManager.GetAllToolsets())
{
    Console.WriteLine($"  - {ts.Name}: {ts.Description}");
}

// List available views (via workspace view manager)
Console.WriteLine("\nAvailable Views:");
foreach (var view in workspace.ViewManager.GetAllViews())
{
    Console.WriteLine($"  - {view.Name} (Type: {view.ViewType})");
}

Console.WriteLine("\nVAS Runner operational - Press any key to exit...");
Console.ReadKey();