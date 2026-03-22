using System.Reflection; 
var assembly = Assembly.GetExecutingAssembly();
var version = assembly.GetName().Version;

Console.WriteLine("Sistema de Inventário");
Console.WriteLine("");
Console.WriteLine($"plataforma: {Environment.OSVersion.Platform}");
Console.WriteLine($"version: {version}");   