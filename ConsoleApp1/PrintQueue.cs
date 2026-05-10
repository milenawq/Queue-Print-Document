using System;
using static System.Console;

namespace ConsoleApp1;

public class PrintQueue
{
    private List<Document> documents = new List<Document>();

    public void AddDocument(Document document)
    {
        documents.Add(document);
        documents.Sort((a, b) => b.Priority.CompareTo(a.Priority));

        WriteLine($"Документ {document.Name} додано у чергу");
    }
    public void RemoveDocument()
    {
        if (documents.Count == 0)
        {
            WriteLine("Черга порожня");
            return;
        }

        Document firstDocument = documents[0];
        WriteLine($"Надруковано: {firstDocument}");
        documents.RemoveAt(0);
    }
    public bool HasDocuments() => documents.Count > 0;
}
