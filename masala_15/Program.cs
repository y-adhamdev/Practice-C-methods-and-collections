
static string getStudentName()
{
    System.Console.Write("Talaba ismini kiriting: ");
    string? name = Console.ReadLine();
    return name!;   
}

static string getStudentEmail()
{
    System.Console.Write("Talaba emalini kiriting: ");
    string? email = Console.ReadLine();
    return email!;  
}

static int getStudentId()
{
    System.Console.Write("Talaba IDsini kiriting: ");
    int id = Convert.ToInt32(Console.ReadLine());
    return id!; 
}


// Tekshirish methodlari.

static bool checkName(string name)
{
    if (string.IsNullOrWhiteSpace(name))
    {
        System.Console.Write("Ism bo'sh, ");
        return false;
    }
    return true;
}

static bool checkID(Dictionary<int, string> studentIds, int id)
{
    if (studentIds.ContainsKey(id)){
        System.Console.Write("ID band, ");
        return false;
    }
    else{
        return true;
    }
    
}

static bool checkEmail(HashSet<string> Emails, string email)
{
    if (string.IsNullOrWhiteSpace(email)){
       
        System.Console.Write("Email bo'sh, ");
        
        return false;
    }

    if (Emails.Contains(email))
    {
        System.Console.Write(" Email band, ");
        return false;
    }
    else{
        return true;
    }
}


Dictionary<int, string> studentsById = new Dictionary<int, string>{};
HashSet<string> studentEmails = new HashSet<string>{};
List<string> students = new List<string>{};

for(int i = 0; i < 7; i++)
{

    int id = getStudentId();
    
    string? name = getStudentName();
    name = name.Trim().ToLowerInvariant();

    string? email = getStudentEmail();
    email = email.Trim().ToLowerInvariant();
   
    bool resultName = checkName(name);
    bool resultEmail = checkEmail(studentEmails, email);
    bool resultID = checkID(studentsById, id);

    if(resultEmail && resultID && resultName)
    {
        studentsById.Add(id, name);
        students.Add(name);
        studentEmails.Add(email);
        System.Console.WriteLine("Qabul.");
    }
    else
    {
        System.Console.WriteLine("rad.");
    }
}