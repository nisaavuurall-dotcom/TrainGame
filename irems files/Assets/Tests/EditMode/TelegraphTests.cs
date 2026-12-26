
using NUnit.Framework;

public class TelegraphTests
{
    [Test]
    public void SendMessage_IncreasesCount()
    {
        var telegraph = new Telegraph();

        telegraph.SendMessage("Train arrived");

        Assert.AreEqual(1, telegraph.Count);
    }

    [Test]
    public void ReadMessage_FollowsFIFO()
    {
        var telegraph = new Telegraph();

        telegraph.SendMessage("First message");
        telegraph.SendMessage("Second message");
        telegraph.SendMessage("Third message");

        Assert.AreEqual("First message", telegraph.ReadMessage());
        Assert.AreEqual("Second message", telegraph.ReadMessage());
        Assert.AreEqual("Third message", telegraph.ReadMessage());
        Assert.AreEqual(0, telegraph.Count);
    }

    [Test]
    public void ReadMessage_EmptyQueue_ReturnsNull()
    {
        var telegraph = new Telegraph();

        Assert.IsNull(telegraph.ReadMessage());
    }

    [Test]
    public void HasMessages_ReturnsCorrectValue()
    {
        var telegraph = new Telegraph();

        Assert.IsFalse(telegraph.HasMessages());

        telegraph.SendMessage("Train arrived");

        Assert.IsTrue(telegraph.HasMessages());

        telegraph.ReadMessage();

        Assert.IsFalse(telegraph.HasMessages());
    }

    [Test]
    public void SendMessage_IgnoresEmptyMessages()
    {
        var telegraph = new Telegraph();

        telegraph.SendMessage("");
        telegraph.SendMessage(null);

        Assert.AreEqual(0, telegraph.Count);
    }
}
