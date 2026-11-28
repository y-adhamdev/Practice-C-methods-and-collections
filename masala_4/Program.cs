List<string> names = new List<string>
{
    "Ali",
    "Vali"  
};

names.Add("Malika");
names.AddRange("Aziza", "Ali");
names[0] = "Valijon";

System.Console.WriteLine($"Elementlar soni: {names.Count}");
foreach(string name in names)
{
    Console.Write(name + " ");
}
Console.WriteLine($"\nCount: {names.Count}");
System.Console.WriteLine($"Capacity: {names.Capacity}");
