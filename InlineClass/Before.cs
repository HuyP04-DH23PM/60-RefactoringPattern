using System;

public class TelephoneNumber
{
    private string officeAreaCode;
    private string officeNumber;

    public TelephoneNumber(string areaCode, string number)
    {
        officeAreaCode = areaCode;
        officeNumber = number;
    }

    public string GetTelephoneNumber()
    {
        return $"({officeAreaCode}) {officeNumber}";
    }
}

public class PersonBefore
{
    private string name;
    private TelephoneNumber telephoneNumber;

    public PersonBefore(string name, string areaCode, string number)
    {
        this.name = name;
        telephoneNumber = new TelephoneNumber(areaCode, number);
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Name: {name}, Phone: {telephoneNumber.GetTelephoneNumber()}");
    }
}
