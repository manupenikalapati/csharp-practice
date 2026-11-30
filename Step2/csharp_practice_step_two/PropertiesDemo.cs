using System;

class StudentResume
{
    string fileName = "student.resume.pdf";
    string fileLocation = @"D:\Students\Resume";
    string fileSize = "3kb";
    string createdDate = "24-04-2025";
    DateTime createdDateTime = DateTime.Now;

    string FileName { get; set; }
    string Filelocation { get; set; }
    string FileSize { get; set; }
    string CreatedDate { get; set; }
    string CreatedDateAndTime { get; set; }

    
    

    static void Main()
    {
        StudentResume studentResume = new StudentResume();
        studentResume.FileSize = "10kb";
        Console.WriteLine(studentResume.FileSize);
    }
}

