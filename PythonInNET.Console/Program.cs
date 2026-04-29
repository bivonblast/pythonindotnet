using Python.Runtime;

Runtime.PythonDLL = "python312.dll";
PythonEngine.Initialize();
using (Py.GIL())
{
    using var scope = Py.CreateScope("test");

    var myData = new MyRecord("Pelle", 25);
    
    scope.Set("input_data", myData.ToPython());

    
    string scriptContent = File.ReadAllText("test.py");
    try
    {
        scope.Exec(scriptContent);
    }
    catch (PythonException e)
    {
        Console.WriteLine(e.Message);
    }

    // Get the captured output
    dynamic sys = scope.Import("sys");
    dynamic output = sys.stdout;
    
    MyRecord result = scope.Get<MyRecord>("input_data");
    
    Console.WriteLine("Script output:\n" + output);

    Console.WriteLine(result);
}

try
{
    PythonEngine.Shutdown();
}
catch (PlatformNotSupportedException)
{
    // Known PythonNet bug on .NET 5+, safe to ignore :D
}

Console.WriteLine("Hello, World!");

record MyRecord(string Name,  int Age);