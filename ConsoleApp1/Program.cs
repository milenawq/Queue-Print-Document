using System;
namespace ConsoleApp1;
class Program
{
    static void Main()
    { 
        PrintQueue queue = new PrintQueue();
        queue.AddDocument(new Document("Документ 1", Priority.Low));
        queue.AddDocument(new Document("Документ 2", Priority.High));
        queue.AddDocument(new Document("Документ 3", Priority.Medium));
        queue.AddDocument(new Document("Документ 4", Priority.High));

        while (queue.HasDocuments()) 
        {
            queue.RemoveDocument();
        }
    }
}