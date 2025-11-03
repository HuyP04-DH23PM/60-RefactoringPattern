using System;

public class PersonAfter
{
    private string name;
    private string officeAreaCode;
    private string officeNumber;

    public PersonAfter(string name, string areaCode, string number)
    {
        this.name = name;
        this.officeAreaCode = areaCode;
        this.officeNumber = number;
    }

    // ✅ Gộp logic của TelephoneNumber vào Person
    public string GetTelephoneNumber()
    {
        return $"({officeAreaCode}) {officeNumber}";
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Name: {name}, Phone: {GetTelephoneNumber()}");
    }
}
