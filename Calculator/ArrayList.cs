using System;

namespace Calculator;

public class ArrayList<T>
{
    private T[] _array;
    private int _count;
    
    public ArrayList(int capacity = 4)
    {
        _array = new T[capacity];
        _count = 0;
    }
    
    public int Count => _count;

    public void Add(T item)
    {
        if (_count == _array.Length)
        {
            T[] extendedArray = new T[_array.Length * 2];
            for (int i = 0; i < _count; i++)
            {
                extendedArray[i] = _array[i];
            }
            _array = extendedArray;
        }
        _array[_count] = item;
        _count++;
    }

    public T this[int index]
    {
        get
        {
            Validator(index);
            return _array[index];
        }
        set
        {
            Validator(index);
            _array[index] = value;
        }
    }
    private void Validator(int index)
    {
        if (index < 0 || index >= _count)
            throw new IndexOutOfRangeException("Index out of range");
    }
    
}