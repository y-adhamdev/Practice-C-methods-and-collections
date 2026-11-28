string[] studentEmails = ["", "   "]; //["  ALI@example.com  ", "ali@example.com", "vali@example.com"];
HashSet<string> Emails = new HashSet<string>{};

for(int i =  0; i < studentEmails.Length; i++)
{
    if (!string.IsNullOrWhiteSpace(studentEmails[0]))
    {
        string email = studentEmails[i].Trim().ToLowerInvariant();
        bool isAdded = Emails.Add(email);
        System.Console.WriteLine(isAdded);
    }
    else
    {
        System.Console.WriteLine("Email bo'sh.");
    }
}
System.Console.WriteLine($"Elementlar soni: {Emails.Count}");

