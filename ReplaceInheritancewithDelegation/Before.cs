// Before.cs
using System;
using System.Collections.Generic;

public class VectorBefore
{
    private List<int> _items = new List<int>();

    public void Add(int item) => _items.Add(item);
    public int RemoveLast()
    {
        int last = _items[^1];
        _items.RemoveAt(_items.Count - 1);
        return last;
    }

    public bool IsEmpty() => _items.Count == 0;
    public int Count => _items.Count;
}

public class StackBefore : VectorBefore
{
    // Stack kế thừa Vector, nhưng chỉ dùng một phần
    public void Push(int value)
    {
        Add(value);
    }

    public int Pop()
    {
        return RemoveLast();
    }

    public bool IsStackEmpty()
    {
        return IsEmpty();
    }
}
