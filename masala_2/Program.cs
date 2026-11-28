static void ShowGrades(int[] grades)
{
    int counter = 0;
    double overall = 0;
    
    foreach(int grade in grades)
    {
        counter++;
        System.Console.WriteLine($"{counter}-baho: {grade}");
        overall += grade;
    }


    System.Console.WriteLine($"Jami: {overall}");

    if(grades.Length != 0)
    {
        System.Console.WriteLine($"O'rtacha: {overall/grades.Length}");

    }else
    {
        System.Console.WriteLine("Baholar hali mavjud emas.\nBo'lish bajarilmaydi.");
    }
    
}

int[] grades = [80, 81];
ShowGrades(grades);



