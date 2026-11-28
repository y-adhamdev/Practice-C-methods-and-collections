List<string> names = new List<string>
{
    "Ali", "Malika", "Madina"
};

string? result = names.Find(IsStartWithMa);
Console.WriteLine(result ?? "Ma bilan boshlanuvchi ism topilmadi.");

static bool IsStartWithMa(string name)
{
    return name.StartsWith("Ma");
}

System.Console.WriteLine("===========================");

foreach(string name in names){
    if (name.StartsWith("Ma"))
    {
        Console.WriteLine(name);
    }
}