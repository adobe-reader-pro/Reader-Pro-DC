using System.Text.Json;
using ReaderProDc;

var mode = "pdfa-2b";
var dpi = 300;
for (var i = 0; i + 1 < args.Length; i += 2)
{
    if (args[i] == "--mode") mode = args[i + 1];
    if (args[i] == "--dpi" && int.TryParse(args[i + 1], out var parsed)) dpi = Math.Clamp(parsed, 150, 600);
}

var job = new DocumentJob("26.001.21782", mode, dpi, true, true);
Console.WriteLine(JsonSerializer.Serialize(job, new JsonSerializerOptions { WriteIndented = true }));
