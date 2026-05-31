using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

enum Priority { Low = 1, Medium = 2, High = 3 }

class Todo
{
    public int Id;
    public string Name = "";
    public DateTime Due;
    public Priority Pri;
    public bool Done;

    public override string ToString()
        => $"[{Id}] {(Done ? "DONE" : "TODO")} | {Name} | Due:{Due:yyyy-MM-dd} | {Pri}";
}

class Program
{
    static List<Todo> list = new();
    static int nextId = 1;

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1-Add  2-Edit  3-Delete  4-Complete  5-View(Sort)  0-Exit");
            Console.Write("Choose: ");
            var c = Console.ReadLine();

            if (c == "0") break;
            if (c == "1") Add();
            else if (c == "2") Edit();
            else if (c == "3") Delete();
            else if (c == "4") Complete();
            else if (c == "5") ViewSorted();
            else Console.WriteLine("Wrong choice!");
        }
    }

    static void Add()
    {
        Console.Write("Name: ");
        var name = Console.ReadLine() ?? "";

        var due = ReadDate("Due (yyyy-MM-dd): ");
        var pri = (Priority)ReadInt("Priority 1=Low 2=Medium 3=High: ", 1, 3);

        list.Add(new Todo { Id = nextId++, Name = name, Due = due, Pri = pri, Done = false });
        Console.WriteLine("Added!");
    }

    static void Edit()
    {
        ShowAll();
        if (list.Count == 0) return;

        int id = ReadInt("Edit ID: ", 1, int.MaxValue);
        var t = list.FirstOrDefault(x => x.Id == id);
        if (t == null) { Console.WriteLine("Not found."); return; }

        Console.Write("New name (blank = keep): ");
        var nn = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(nn)) t.Name = nn;

        Console.Write("New due (yyyy-MM-dd, blank = keep): ");
        var ds = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(ds) &&
            DateTime.TryParseExact(ds, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var nd))
            t.Due = nd;

        Console.Write("New priority 1/2/3 (blank = keep): ");
        var ps = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(ps) && int.TryParse(ps, out var p) && p >= 1 && p <= 3)
            t.Pri = (Priority)p;

        Console.WriteLine("Edited!");
    }

    static void Delete()
    {
        ShowAll();
        if (list.Count == 0) return;

        int id = ReadInt("Delete ID: ", 1, int.MaxValue);
        var t = list.FirstOrDefault(x => x.Id == id);
        if (t == null) { Console.WriteLine("Not found."); return; }

        list.Remove(t);
        Console.WriteLine("Deleted!");
    }

    static void Complete()
    {
        ShowAll();
        if (list.Count == 0) return;

        int id = ReadInt("Complete ID: ", 1, int.MaxValue);
        var t = list.FirstOrDefault(x => x.Id == id);
        if (t == null) { Console.WriteLine("Not found."); return; }

        t.Done = true;
        Console.WriteLine("Completed!");
    }

    static void ViewSorted()
    {
        if (list.Count == 0) { Console.WriteLine("(empty)"); return; }

        var sorted = list
            .OrderBy(x => x.Due)
            .ThenByDescending(x => x.Pri)
            .ToList();

        Console.WriteLine("\n--- SORTED BY DUE THEN PRIORITY ---");
        foreach (var t in sorted) Console.WriteLine(t);
    }

    static void ShowAll()
    {
        Console.WriteLine("\n--- TASKS ---");
        if (list.Count == 0) { Console.WriteLine("(empty)"); return; }
        foreach (var t in list) Console.WriteLine(t);
    }

    static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                return d;
            Console.WriteLine("Wrong date! Example: 2026-01-15");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var x) && x >= min && x <= max) return x;
            Console.WriteLine("Wrong number!");
        }
    }
}
