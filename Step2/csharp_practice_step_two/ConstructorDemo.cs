using System;

class FileDetailsConstructor
{

    string fileName = "ram_resume";
    string fileLocation = @"D:\Students\Resumes";
    string fileSize = "2kb";
    string createdDate = "Mar-03-2024";
    DateTime createdDateTime = DateTime.Now;

    public FileDetailsConstructor()
    {
        Console.WriteLine("Constructor is created");
        Console.WriteLine(this.fileName);
        Console.WriteLine(this.fileLocation);
        Console.WriteLine(this.fileSize);
        Console.WriteLine(this.createdDate);
    }

    public FileDetailsConstructor(string fileName)
    {
        Console.WriteLine(this.fileName = fileName);
    }

    static void Main()
    {
        FileDetailsConstructor filedetails = new FileDetailsConstructor();
        FileDetailsConstructor fileOne = new FileDetailsConstructor("studentResume.pdf");

    }
}



