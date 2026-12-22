using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public class MyStack<T>
{
    private T[] _items = new T[4];
    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;

    public void Push(T item)
    {
        if (Count == _items.Length) Array.Resize(ref _items, _items.Length * 2);
        _items[Count++] = item;
    }

    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст");
        return _items[--Count];
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст");
        return _items[Count - 1];
    }
}

public class MyQueue<T>
{
    private T[] _items = new T[4];
    private int _head, _tail;
    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;

    public void Enqueue(T item)
    {
        if (Count == _items.Length)
        {
            var next = new T[_items.Length * 2];
            for (int i = 0; i < Count; i++)
                next[i] = _items[(_head + i) % _items.Length];
            _items = next; _head = 0; _tail = Count;
        }
        _items[_tail] = item;
        _tail = (_tail + 1) % _items.Length;
        Count++;
    }

    public T Dequeue()
    {
        if (IsEmpty) throw new InvalidOperationException("Очередь пуста");
        T item = _items[_head];
        _head = (_head + 1) % _items.Length;
        Count--;
        return item;
    }

    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Очередь пуста");
        return _items[_head];
    }
}

[TaskInfo(19)]
public sealed class Task19_MyStackAndQueue : ITask
{
    public string Title => "Свой стек/очередь на массиве";
    public string Description => "Реализовать MyStack<T> и MyQueue<T> на массиве.";
    public string[] Requirements => new[]
    {
        "Stack: Push/Pop/Peek/Count/IsEmpty",
        "Queue: Enqueue/Dequeue/Peek/Count/IsEmpty",
        "Расширение массива при переполнении",
        "Pop/Dequeue на пустой — InvalidOperationException"
    };

    public void Run()
    {
        var stack = new MyStack<int>();
        for (int i = 1; i <= 5; i++) stack.Push(i);
        Console.WriteLine($"Stack: count={stack.Count}, peek={stack.Peek()}, pop={stack.Pop()}");

        var queue = new MyQueue<string>();
        queue.Enqueue("a"); queue.Enqueue("b"); queue.Enqueue("c");
        Console.WriteLine($"Queue: count={queue.Count}, peek={queue.Peek()}, dequeue={queue.Dequeue()}");

        try { new MyStack<int>().Pop(); }
        catch (InvalidOperationException ex) { Console.WriteLine("Ожидаемая ошибка: " + ex.Message); }
    }
}
