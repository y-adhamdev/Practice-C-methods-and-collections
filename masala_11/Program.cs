using System.Runtime.CompilerServices;

int[] grades = [];

int passed = 0;
int failed = 0;

foreach(int grade in grades)
{
    if(grade >= 0 && grade <= 100)
    {
        if(grade >= 60)
        {
            passed++;
        }
        else
        {
            failed++;
        }
    }
}

System.Console.WriteLine($"O'tganlar soni: {passed}");
System.Console.WriteLine($"Yiqilganlar soni: {failed}");