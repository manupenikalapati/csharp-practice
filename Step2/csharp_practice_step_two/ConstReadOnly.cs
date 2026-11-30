using System;

class ConstReadOnly
{
    const double pie = 3.14;

    readonly string createdDate = "20-02-2024";

    public ConstReadOnly(string date)
    {
       createdDate = date;
    }

    static void Main()
    {
        Console.WriteLine($"Pie value is : {ConstReadOnly.pie}");

        ConstReadOnly file1 = new ConstReadOnly("12-04-2024");
        Console.WriteLine(file1.createdDate);
    }
}




