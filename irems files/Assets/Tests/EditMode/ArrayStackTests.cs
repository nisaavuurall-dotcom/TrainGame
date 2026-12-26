using NUnit.Framework;

public class ArrayStackTests
{
 [Test]
 public void PushVePopDogruCalısiyorMu()
 {
   ArrayStack<int> Stack = new ArrayStack<int>(3);
        Stack.Push(10);
        Stack.Push(20);
        Stack.Push(30);

        bool success = Stack.TryPop(out int result);

        Assert.IsTrue(success);
        Assert.AreEqual(30, result);
        Assert.AreEqual(2, Stack.Count);
    }
    [Test]
    public void PeekElemanSilmedenGösteriyorMu()
    {
        ArrayStack<int> stack = new ArrayStack<int>(3);

        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        bool success = stack.Trypeek(out int result);

        Assert.IsTrue(success);
        Assert.AreEqual(30, result);
        Assert.AreEqual(3, stack.Count);
    }
    [Test]
    public void GrowKapasiteDoluncaCalisiyorMu()
    {
        ArrayStack<int> stack = new ArrayStack<int>(1);
        stack.Push(10);
        stack.Push(20);

        Assert.AreEqual(2, stack.Count);

        stack.TryPop(out int result);

        Assert.AreEqual(20, result);
    }
}