List<int> grades = new List<int>
{
    75, 90, 80, 60, 90  
};
List<int> selectedGrades = new List<int>{};

foreach(int grade in grades)
{
    if(grade >= 80)
    {
        selectedGrades.Add(grade);
    }
}


if(selectedGrades.Count == 0)
{
    System.Console.WriteLine("Mos baholar yo'q.");
}
else
{
    System.Console.WriteLine("Asl ro'yxat:");
    foreach(int grade in grades)
    {
        System.Console.Write(grade + " ");
    }

    System.Console.WriteLine("\nSaralangan elementlar ro'yxati:");
    foreach(int grade in selectedGrades)
    {
        System.Console.Write(grade + " ");
    }
    System.Console.WriteLine($"\nElementlar soni: {selectedGrades.Count}");
}

// HashSet da biz takroriy elementlarni ishlata olmaymiz. Bu talabalarning ballarini saqlovchi ro'yxat. Bir nechta talaba bir xil ball olishi mumkin. Shu sababli biz Listdan foydalandik.   
