int[] grades = [];

if(grades.Length != 0)
{
    int max = grades[0];
    int min = grades[0];
    
    for(int i = 0; i < grades.Length; i++)
    {
        if(max < grades[i]) max = grades[i];
        if(min > grades[i]) min = grades[i];
    }
    System.Console.WriteLine($"Eng katta qiymat: {max}");
    System.Console.WriteLine($"Eng kichik qiymat: {min}");

}
else
{
    System.Console.WriteLine("Baholar hali yo'q.");
}

// Bu yerda eng kichik sonni yani max va minni 0 deb ololmaymiz, sababi bizning arrayda manfiy sonlar mavjud bo'lsa bizning natijamiz mantiqiy xatolik bo'lishi mumkin