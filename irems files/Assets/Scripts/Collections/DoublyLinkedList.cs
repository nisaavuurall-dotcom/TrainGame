
using System;

public sealed class DoublyLinkedList<T>
{
    public DLNode<T> Head;
    public DLNode<T> Tail;
    public int Count;

    // Add a node to the end
    public DLNode<T> AddLast(T value)
    {
        DLNode<T> node = new DLNode<T>(value);

        if (Head == null)
        {
            Head = node;
            Tail = node;
        }
        else
        {
            node.Prev = Tail;
            Tail.Next = node;
            Tail = node;
        }

        Count++;
        return node;
    }

    // Insert a node after another node
    public DLNode<T> InsertAfter(DLNode<T> n, T value)
    {
        if (n == null)
            throw new ArgumentNullException(nameof(n));

        if (n == Tail)
            return AddLast(value);

        DLNode<T> node = new DLNode<T>(value);

        node.Prev = n;
        node.Next = n.Next;

        n.Next.Prev = node;
        n.Next = node;

        Count++;
        return node;
    }

    // Remove a node
    public void Remove(DLNode<T> n)
    {
        if (n == null)
            return;

        if (n.Prev != null)
            n.Prev.Next = n.Next;
        else
            Head = n.Next;

        if (n.Next != null)
            n.Next.Prev = n.Prev;
        else
            Tail = n.Prev;

        n.Prev = null;
        n.Next = null;

        Count--;
    }

    // Split the list after a node
    public DoublyLinkedList<T> SplitAfter(DLNode<T> n)
    {
        if (n == null)
            throw new ArgumentNullException(nameof(n));

        DoublyLinkedList<T> other = new DoublyLinkedList<T>();

        if (n.Next == null)
            return other;

        other.Head = n.Next;
        other.Tail = Tail;

        other.Head.Prev = null;
        n.Next = null;
        Tail = n;

        DLNode<T> current = other.Head;

        while (current != null)
        {
            other.Count++;
            current = current.Next;
        }

        Count -= other.Count;

        return other;
    }

    // Join two lists
    public void Concat(DoublyLinkedList<T> other)
    {
        if (other == null || other == this || other.Head == null)
            return;

        if (Head == null)
        {
            Head = other.Head;
            Tail = other.Tail;
        }
        else
        {
            Tail.Next = other.Head;
            other.Head.Prev = Tail;
            Tail = other.Tail;
        }

        Count += other.Count;

        other.Head = null;
        other.Tail = null;
        other.Count = 0;
    }

    // Reverse the list
    public void Reverse()
    {
        DLNode<T> current = Head;

        while (current != null)
        {
            DLNode<T> next = current.Next;

            current.Next = current.Prev;
            current.Prev = next;

            current = next;
        }

        DLNode<T> temp = Head;
        Head = Tail;
        Tail = temp;
    }
}
