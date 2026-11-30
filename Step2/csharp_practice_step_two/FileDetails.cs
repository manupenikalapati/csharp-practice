using System;

internal class FileDetails
{
    string fileName = "ram_resume";
    string fileLocation = @"D:\Students\Resumes";
    string fileSize = "2kb";
    string createdDate = "Mar-03-2024";
    DateTime createdDateTime = DateTime.Now;

    void showMessage(string fileName, string fileLocation)
    {
        Console.WriteLine($"Hello file name is {fileName} and file location is {fileLocation}");
    }
    

    static void Main()
    {
        FileDetails fileDetails = new FileDetails();

        //Console.WriteLine(fileDetails.fileName);
        //Console.WriteLine(fileDetails.fileLocation);
        //Console.WriteLine(fileDetails.fileSize);
        //Console.WriteLine(fileDetails.createdDate);
        //Console.WriteLine(fileDetails.createdDateTime);

        fileDetails.showMessage(fileDetails.fileName, fileDetails.fileLocation);

        //Console.WriteLine("print latest details");

        //fileDetails.fileName = "salaryslip.pdf";
        //fileDetails.fileLocation = @"D:\Students\salaryslips";
        //fileDetails.fileSize = "5kb";
        //fileDetails.createdDate = "30-02-2026";
        //fileDetails.createdDateTime = DateTime.Now;

        //Console.WriteLine(fileDetails.fileName);
        //Console.WriteLine(fileDetails.fileLocation);
        //Console.WriteLine(fileDetails.fileSize);
        //Console.WriteLine(fileDetails.createdDate);
        //Console.WriteLine(fileDetails.createdDateTime);




    }
}



