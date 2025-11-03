using System;

// ❌ Trước khi Refactor: có 2 subclass chỉ khác nhau ở giá trị hằng
public abstract class Person_Before
{
    public abstract char GetCode();
}

public class Male : Person_Before
{
    public override char GetCode() => 'M';
}

public class Female : Person_Before
{
    public override char GetCode() => 'F';
}
