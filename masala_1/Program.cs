static void showName()
{
    System.Console.Write("Ism kiriting: ");
    string? name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Ism bo'sh");
    }
    else
    {
        name = name.Trim();
        System.Console.WriteLine($"Ism: {name}");
        System.Console.WriteLine($"Ism uzunligi: {name.Length}");
        System.Console.WriteLine($"Birinchi harf: {name[0]}");
    }

}

showName();