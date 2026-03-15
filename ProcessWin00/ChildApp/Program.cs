Console.WriteLine("Child started");
if (args.Length > 0)
{
    foreach (var a in args)
    {
        Console.WriteLine(a);
    }
}
Console.WriteLine("Child finished");
Console.ReadLine();
