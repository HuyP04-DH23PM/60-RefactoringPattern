using System;

public class PersonBefore
{
    private string name;
    private string officeAreaCode;
    private string officeNumber;

    public PersonBefore(string name, string officeAreaCode, string officeNumber)
    {
        this.name = name;
        this.officeAreaCode = officeAreaCode;
        this.officeNumber = officeNumber;
    }

    public string GetTelephoneNumber()
    {
        return $"({officeAreaCode}) {officeNumber}";
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Name: {name}, Phone: {GetTelephoneNumber()}");
    }
}
