// After.cs
using System;
using System.Collections.Generic;

public class VectorAfter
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

public class StackAfter
{
    private readonly VectorAfter _vector = new VectorAfter(); // ✅ Delegate

    public void Push(int value) => _vector.Add(value);
    public int Pop() => _vector.RemoveLast();
    public bool IsEmpty() => _vector.IsEmpty();
    public int Count => _vector.Count;
}
