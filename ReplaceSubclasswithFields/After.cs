using System;

// ✅ Sau khi Refactor: bỏ subclass, thay bằng field trong class cha
public class Person_After
{
    private readonly char _code;
    public string Name { get; }

    public Person_After(string name, char code)
    {
        Name = name;
        _code = code;
    }

    public char GetCode() => _code;

    public override string ToString() => $"{Name} ({_code})";
}
