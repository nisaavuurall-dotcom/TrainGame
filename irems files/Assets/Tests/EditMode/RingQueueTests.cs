using NUnit.Framework;

public class RingQueueTests
{
    [Test]
    public void FIFO_DogruCalisiyorMu()
    {
        RingQueue<int> queue = new RingQueue<int>(3);

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);

        Assert.AreEqual(10, queue.Dequeue());
        Assert.AreEqual(20, queue.Dequeue());
        Assert.AreEqual(30, queue.Dequeue());

        Assert.AreEqual(0, queue.Count);
    }
    [Test]
    public void BosKuyrukFalseDonuyorMu()
    {
        RingQueue<int> queue = new RingQueue<int>(3);

        bool success = queue.TryDequeue(out int result);

        Assert.IsFalse(success);
        Assert.AreEqual(0, result);
        Assert.AreEqual(0, queue.Count);
    }
    [Test]
    public void PeekElemaniSilmedenGosteriyorMu()
    {
        RingQueue<int> queue = new RingQueue<int>(3);

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);

        bool success = queue.TryPeek(out int result);

        Assert.IsTrue(success);
        Assert.AreEqual(10, result);
        Assert.AreEqual(3, queue.Count);
        Assert.AreEqual(10, queue.Dequeue());
    }
    [Test]
    public void WrapVeGrowDogruCalisiyorMu()
    {
        RingQueue<int> queue = new RingQueue<int>(3);

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);

        Assert.AreEqual(10, queue.Dequeue());

        queue.Enqueue(40);
        queue.Enqueue(50);

        Assert.AreEqual(4, queue.Count);

        Assert.AreEqual(20, queue.Dequeue());
        Assert.AreEqual(30, queue.Dequeue());
        Assert.AreEqual(40, queue.Dequeue());
        Assert.AreEqual(50, queue.Dequeue());

        Assert.AreEqual(0, queue.Count);
    }
}
