using PPTFilesSystem;
using System;




namespace MainProgramSystem
{
    class MainProgram
    {
        public static void Main()
        {
            ExcelFilesSystem.Jan_File excel_jan_file = new ExcelFilesSystem.Jan_File();
            Console.WriteLine(excel_jan_file.fileName);

            ExcelFilesSystem.Feb_File excel_feb_file = new ExcelFilesSystem.Feb_File();
            Console.WriteLine(excel_feb_file.fileName);

            ExcelFilesSystem.Mar_File excel_mar_file = new ExcelFilesSystem.Mar_File();
            Console.WriteLine(excel_mar_file.fileName);

            WordFilesSystem.Jan_File jan_word_file = new WordFilesSystem.Jan_File();

            Jan_File ppt_jan_file = new Jan_File();
            Console.WriteLine(ppt_jan_file.fileName);

            Feb_File ppt_feb_file = new Feb_File();
            Console.WriteLine(ppt_feb_file.fileName);

            Mar_File ppt_mar_file = new Mar_File();
            Console.WriteLine(ppt_mar_file.fileName);

           

            
        }
    }
}

