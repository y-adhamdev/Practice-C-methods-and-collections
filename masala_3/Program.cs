static void ShowSelectedGrade(int[] grades, int gradeNumber){
    if(gradeNumber > 0 && gradeNumber <= grades.Length && grades.Length != 0)
    {
        System.Console.WriteLine(grades[gradeNumber -1]);
    }
    else
    {
        System.Console.WriteLine("Raqam noto'g'ri.");
    }
}

int[] grades = [80, 90, 100];
int gradeNumber = -4;

ShowSelectedGrade(grades, gradeNumber);