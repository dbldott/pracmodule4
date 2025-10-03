using System;
using Documents;
using Creators;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose document type (Report, Resume, Letter, Invoice):");
        string input = Console.ReadLine();

        DocumentCreator creator = input.ToLower() switch
        {
            "report" => new ReportCreator(),
            "resume" => new ResumeCreator(),
            "letter" => new LetterCreator(),
            "invoice" => new InvoiceCreator(),
            _ => null
        };

        if (creator != null)
        {
            Document doc = creator.CreateDocument();
            doc.Open();
        }
        else
        {
            Console.WriteLine("Unknown document type!");
        }
    }
}