static void showEmails(HashSet<string> Emails)
{
    foreach(string email in Emails)
    {
        System.Console.Write(email + " ");
    }
    System.Console.WriteLine($"\nEmaillar soni: {Emails.Count}");
}

HashSet<string> A = new HashSet<string>
{
     "Ali", "Vali", "Malika"
};

HashSet<string> B = new HashSet<string>
{
     "Vali", "Aziza"
};

// A.UnionWith(B);
// showEmails(A);

// A.IntersectWith(B);
// showEmails(A);

A.ExceptWith(B);
showEmails(A);










