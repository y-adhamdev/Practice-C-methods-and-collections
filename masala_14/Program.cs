using System.Reflection.Metadata;

Dictionary<int, int> minutesById = new Dictionary<int, int>
{
    {101, 20},
    {102, 30}
};

int[] completedSessionIds = [101, 102, 101, 999];

for(int i = 0; i < completedSessionIds.Length; i++)
{
    if(minutesById.TryGetValue(completedSessionIds[i], out int j))
    {
        minutesById[completedSessionIds[i]] += 10;   
    }
    else
    {
        System.Console.WriteLine($"ID topilmadi: {completedSessionIds[i]}");
    }
}

foreach(int key in minutesById.Keys)
{
    System.Console.WriteLine($"{key} => {minutesById[key]}");
}