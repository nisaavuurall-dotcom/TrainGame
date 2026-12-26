
using NUnit.Framework;

public class ObjectPoolTests
{
    [Test]
    public void Pool_InitialCapacity()
    {
        var pool = new ObjectPool<Passenger>(
            () => new Passenger(0, ""), 4
        );

        Assert.AreEqual(4, pool.Count);
    }

    [Test]
    public void Get_DecreasesCount()
    {
        var pool = new ObjectPool<Passenger>(
            () => new Passenger(0, ""), 4
        );

        var passenger = pool.Get();

        Assert.IsNotNull(passenger);
        Assert.AreEqual(3, pool.Count);
    }

    [Test]
    public void Release_IncreasesCount()
    {
        var pool = new ObjectPool<Passenger>(
            () => new Passenger(0, ""), 4
        );

        var passenger = pool.Get();

        pool.Release(passenger);

        Assert.AreEqual(4, pool.Count);
    }

    [Test]
    public void Pool_ReusesObject()
    {
        var pool = new ObjectPool<Passenger>(
            () => new Passenger(0, ""), 4
        );

        var first = pool.Get();

        pool.Release(first);

        var second = pool.Get();

        Assert.AreSame(first, second);
    }

    [Test]
    public void Get_EmptyPool_CreatesObject()
    {
        var pool = new ObjectPool<Passenger>(
            () => new Passenger(0, ""), 1
        );

        var first = pool.Get();
        var second = pool.Get();

        Assert.IsNotNull(second);
        Assert.AreNotSame(first, second);
        Assert.AreEqual(0, pool.Count);
    }
}
