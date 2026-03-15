using System;

namespace Calculator;

public class ArrayStack<T>
{
    private T[] _array;
    private int _count;

    public ArrayStack(int capacity = 4)
    {
        _array = new T[capacity];
        _count = 0;
    }
    public bool IsEmpty => _count == 0;
    public int Count => _count;

    public void Push(T item)
    {
        if (_count == _array.Length)
        {
            T[] extendedArray = new T[_array.Length * 2];
            for (int i = 0; i < _array.Length; i++)
            {
                extendedArray[i] = _array[i];
            }
            _array = extendedArray;
        }
        _array[_count] = item;
        _count++;
    }

    public T Pop()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Stack is empty");
        _count--;
        return _array[_count];
    }

    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Stack is empty");
        return _array[_count - 1];
    }
    
}