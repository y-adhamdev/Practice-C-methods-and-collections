
string[] students = ["Ali", "Vali", "Ali", "Malika", "Vali", "Ali"];
Dictionary<string, int> nameCounts = new Dictionary<string, int>{};

if(students.Length != 0)
{
    for(int i = 0; i < students.Length; i++)
    {
        if(!nameCounts.TryGetValue(students[i], out int j))
        {
            nameCounts.Add(students[i], ++j);
        }
        else
        {
            nameCounts[students[i]]++;
        }
    }
}
else
{
    System.Console.WriteLine("Ismlar yo'q.");
}

// string[] names = nameCounts.Keys.ToArray();

foreach(string key in nameCounts.Keys)
{
    System.Console.WriteLine($"{key} -> {nameCounts[key]}");
}