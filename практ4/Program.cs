using System;
using System.Text;

interface Document
{
    void Open();
}

class Report : Document
{
    public void Open()
    {
        Console.WriteLine("Есеп (Report) ашылды.");
    }
}

class Resume : Document
{
    public void Open()
    {
        Console.WriteLine("Түйіндеме (Resume) ашылды.");
    }
}

class Letter : Document
{
    public void Open()
    {
        Console.WriteLine("Хат (Letter) ашылды.");
    }
}

class Invoice : Document
{
    public void Open()
    {
        Console.WriteLine("Шот-фактура (Invoice) ашылды.");
    }
}

abstract class DocumentCreator
{
    public abstract Document CreateDocument();
}

class ReportCreator : DocumentCreator
{
    public override Document CreateDocument()
    {
        return new Report();
    }
}

class ResumeCreator : DocumentCreator
{
    public override Document CreateDocument()
    {
        return new Resume();
    }
}

class LetterCreator : DocumentCreator
{
    public override Document CreateDocument()
    {
        return new Letter();
    }
}

class InvoiceCreator : DocumentCreator
{
    public override Document CreateDocument()
    {
        return new Invoice();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("Құжат түрін таңдаңыз:");
        Console.WriteLine("1 - Report");
        Console.WriteLine("2 - Resume");
        Console.WriteLine("3 - Letter");
        Console.WriteLine("4 - Invoice");

        string choice = Console.ReadLine();
        DocumentCreator creator = null;

        switch (choice)
        {
            case "1":
                creator = new ReportCreator();
                break;
            case "2":
                creator = new ResumeCreator();
                break;
            case "3":
                creator = new LetterCreator();
                break;
            case "4":
                creator = new InvoiceCreator();
                break;
            default:
                Console.WriteLine("Қате таңдау.");
                return;
        }

        Document document = creator.CreateDocument();
        document.Open();

        Console.ReadLine();
    }
}
