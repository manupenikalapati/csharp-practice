using System;


class PDFFile
{
    public string fileName;
    public string fileLocation;
    public string fileSize;
    public string createdDate;
}

class PDFFileSystem
{
    public void showPdfFileNameLength(string[] fileNames)
    {
        Console.WriteLine(fileNames.Length);
    }

    public void printEveryPdfFileName(string[] fileNames)
    {
        foreach(string item in fileNames)
        {
            Console.WriteLine($"file name is: {item}");
        }
    }

    public void pdfFilesLength(PDFFile[] files)
    {
        Console.WriteLine(files.Length);
    }

    public PDFFile getPdfFile(PDFFile[] files)
    {
        return files[1];
    }
}

class PDFProgram
{
    static void Main()
    {
        PDFFileSystem pdfFileSystem = new PDFFileSystem();
        string[] fileNames = { "PDFFile1.pdf", "PDFFile2.pdf", "PDFFile3.pdf" };
        pdfFileSystem.showPdfFileNameLength(fileNames);
        pdfFileSystem.printEveryPdfFileName(fileNames);

        PDFFile pdfFileMarch = new PDFFile()
        {
            fileName = "resume.pdf",
            fileLocation = @"D:/Downloads",
            fileSize = "4kb",
            createdDate = "20-01-2024"
        };

        PDFFile pdfFileApril = new PDFFile()
        {
            fileName = "salary.pdf",
            fileLocation = @"D:/Downloads/files",
            fileSize = "5kb",
            createdDate = "30-05-2023"
        };

        PDFFile pdfFileMay = new PDFFile()
        {
            fileName = "myresume.pdf",
            fileLocation = @"D:/Downloads/files/resumes",
            fileSize = "6kb",
            createdDate = "25-06-2022"
        };


        PDFFile[] excelfilesList = new PDFFile[]
        {
            pdfFileMarch,
            pdfFileApril,
            pdfFileMay
        };


        pdfFileSystem.pdfFilesLength(excelfilesList);

        PDFFile result = pdfFileSystem.getPdfFile(excelfilesList);

        Console.WriteLine(result.fileName);

    }
}


