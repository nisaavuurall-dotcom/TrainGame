
using NUnit.Framework;

public class DoublyLinkedListTests
{
    // Test AddLast
    [Test]
    public void AddLast_AddsNode()
    {
        var list = new DoublyLinkedList<int>();

        list.AddLast(10);
        list.AddLast(20);

        Assert.AreEqual(2, list.Count);
        Assert.AreEqual(10, list.Head.Value);
        Assert.AreEqual(20, list.Tail.Value);
        Assert.AreSame(list.Head, list.Tail.Prev);
    }

    // Test InsertAfter
    [Test]
    public void InsertAfter_InsertsNode()
    {
        var list = new DoublyLinkedList<int>();

        var first = list.AddLast(10);
        list.AddLast(30);

        var middle = list.InsertAfter(first, 20);

        Assert.AreEqual(3, list.Count);
        Assert.AreEqual(20, first.Next.Value);
        Assert.AreEqual(30, middle.Next.Value);
        Assert.AreSame(first, middle.Prev);
    }

    // Test Remove
    [Test]
    public void Remove_RemovesNode()
    {
        var list = new DoublyLinkedList<int>();

        var first = list.AddLast(10);
        var middle = list.AddLast(20);
        var last = list.AddLast(30);

        list.Remove(middle);

        Assert.AreEqual(2, list.Count);
        Assert.AreSame(last, first.Next);
        Assert.AreSame(first, last.Prev);
    }

    // Test SplitAfter
    [Test]
    public void SplitAfter_SplitsList()
    {
        var list = new DoublyLinkedList<int>();

        list.AddLast(10);
        var second = list.AddLast(20);
        list.AddLast(30);
        list.AddLast(40);

        var other = list.SplitAfter(second);

        Assert.AreEqual(2, list.Count);
        Assert.AreEqual(2, other.Count);
        Assert.AreEqual(20, list.Tail.Value);
        Assert.AreEqual(30, other.Head.Value);
        Assert.IsNull(list.Tail.Next);
        Assert.IsNull(other.Head.Prev);
    }

    // Test Concat
    [Test]
    public void Concat_JoinsLists()
    {
        var first = new DoublyLinkedList<int>();
        var second = new DoublyLinkedList<int>();

        first.AddLast(10);
        first.AddLast(20);

        second.AddLast(30);
        second.AddLast(40);

        first.Concat(second);

        Assert.AreEqual(4, first.Count);
        Assert.AreEqual(40, first.Tail.Value);
        Assert.AreEqual(30, first.Head.Next.Next.Value);
        Assert.AreEqual(0, second.Count);
        Assert.IsNull(second.Head);
    }

    // Test Reverse
    [Test]
    public void Reverse_ReversesList()
    {
        var list = new DoublyLinkedList<int>();

        list.AddLast(10);
        list.AddLast(20);
        list.AddLast(30);

        list.Reverse();

        Assert.AreEqual(30, list.Head.Value);
        Assert.AreEqual(20, list.Head.Next.Value);
        Assert.AreEqual(10, list.Tail.Value);
        Assert.AreEqual(3, list.Count);
        Assert.IsNull(list.Head.Prev);
        Assert.IsNull(list.Tail.Next);
    }
}
