using System;

namespace ConsoleApp1;
public enum Priority
{
    Low,
    Medium,
    High
}

public class Document
{
    public string Name { get; set; }
    public Priority Priority { get; set; }
    public Document(string name, Priority priority)
    {
        Name = name;
        Priority = priority;
    }
    public override string ToString() => $"Документ: {Name}, Пріоритет: {Priority}";

}
