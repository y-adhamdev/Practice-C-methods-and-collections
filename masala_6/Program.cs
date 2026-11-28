static bool TryRemoveStudent(List<string> students, int studentNumber)
{
    if(studentNumber > 0 && studentNumber <= students.Count)
    {
        students.RemoveAt(studentNumber - 1);
        return true;
    }
    return false;
}


List<string> students = new List<string>
{
    "Ali", "Vali", "Malika"
};
int studentNumber = 0;

bool isRemoved = TryRemoveStudent(students, studentNumber);

if(isRemoved)
{
    System.Console.WriteLine($"Holat: {isRemoved}");
    System.Console.WriteLine($"Elementlar soni: {students.Count}");
    
    foreach(string student in students)
    {
        System.Console.Write(student + " ");
    }
    System.Console.WriteLine("\n");

}
else
{
    System.Console.WriteLine($"Holat: {isRemoved}");
    System.Console.WriteLine($"Elementlar soni: {students.Count}");
    System.Console.WriteLine("Ro'yxat o'zgarmaydi.");
}