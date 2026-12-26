
using NUnit.Framework;

public class PlatformQueueTests
{
    [Test]
    public void Enqueue_AddsPassenger()
    {
        var queue = new PlatformQueue();

        queue.Enqueue(new Passenger(1, "Station A"));

        Assert.AreEqual(1, queue.Count);
    }

    [Test]
    public void BoardNext_FollowsFIFO()
    {
        var queue = new PlatformQueue();

        queue.Enqueue(new Passenger(1, "Station A"));
        queue.Enqueue(new Passenger(2, "Station B"));

        Assert.AreEqual(1, queue.BoardNext().Id);
        Assert.AreEqual(2, queue.BoardNext().Id);
        Assert.AreEqual(0, queue.Count);
    }

    [Test]
    public void BoardNext_SkipsCancelledPassenger()
    {
        var queue = new PlatformQueue();

        var first = new Passenger(1, "Station A");
        var second = new Passenger(2, "Station B");

        queue.Enqueue(first);
        queue.Enqueue(second);

        queue.CancelPassenger(first);

        Assert.AreEqual(2, queue.BoardNext().Id);
        Assert.AreEqual(0, queue.Count);
    }

    [Test]
    public void BoardNext_EmptyQueue_ReturnsNull()
    {
        var queue = new PlatformQueue();

        Assert.IsNull(queue.BoardNext());
    }

    [Test]
    public void BoardNext_AllCancelled_ReturnsNull()
    {
        var queue = new PlatformQueue();

        var passenger = new Passenger(1, "Station A");

        queue.Enqueue(passenger);
        queue.CancelPassenger(passenger);

        Assert.IsNull(queue.BoardNext());
        Assert.AreEqual(0, queue.Count);
    }
}
