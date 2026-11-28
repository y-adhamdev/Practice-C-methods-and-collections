using System.Runtime.ConstrainedExecution;

static void TryGetValue(Dictionary<int, string> students, int ID)
{
    if(students.TryGetValue(ID, out string? name))
    {
        System.Console.WriteLine(name);
    }
    else
    {
        System.Console.WriteLine("Talaba topilmadi.");
    }
}


Dictionary<int, string> students = new Dictionary<int, string>
{
    {101, "Ali"},
    {102, "Vali"}
};

TryGetValue(students, 101);
TryGetValue(students, 999);

students[101] = "Alisher";

System.Console.WriteLine($"101 - talaba: {students[101]}");
System.Console.WriteLine($"Elementlar soni: {students.Count}");

students.Add(103, "Ali");
System.Console.WriteLine(students.Count);


bool isRemoved = students.Remove(102);
System.Console.WriteLine($"102 removed: {isRemoved}");

isRemoved = students.Remove(999);
System.Console.WriteLine($"999 removed: {isRemoved}");

// Dictionarylarda Keylar yagona bo'ladi, lekin value takrorlanishi mumkin.

