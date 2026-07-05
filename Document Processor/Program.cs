using System;

public abstract class DocumentProcessor
{
    public void Process()
    {
        OpenFile();
        ValidateFormat();
        ProcessContent();
        SaveResult();
        LogCompletion();
    }

    public void OpenFile()
    {
        Console.WriteLine("Executing: OpenFile()");
    }

    public void ValidateFormat()
    {
        Console.WriteLine("Executing: ValidateFormat()");
    }

    public void SaveResult()
    {
        Console.WriteLine("Executing: SaveResult()");
    }

    public void LogCompletion()
    {
        Console.WriteLine("Executing: LogCompletion()");
    }

    public abstract void ProcessContent();
}

public class PdfProcessor : DocumentProcessor
{
    public override void ProcessContent()
    {
        Console.WriteLine("Custom Step -> PDF: Extracting text from PDF.");
    }
}

public class ExcelProcessor : DocumentProcessor
{
    public override void ProcessContent()
    {
        Console.WriteLine("Custom Step -> Excel: Summing numbers and calculating average.");
    }
}

public class WordProcessor : DocumentProcessor
{
    public override void ProcessContent()
    {
        Console.WriteLine("Custom Step -> Word: Counting words in the document.");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Testing PDF Processor ===");
        DocumentProcessor pdf = new PdfProcessor();
        pdf.Process();

        Console.WriteLine("\n=== Testing Excel Processor ===");
        DocumentProcessor excel = new ExcelProcessor();
        excel.Process();

        Console.WriteLine("\n=== Testing Word Processor ===");
        DocumentProcessor word = new WordProcessor();
        word.Process();
    }
}