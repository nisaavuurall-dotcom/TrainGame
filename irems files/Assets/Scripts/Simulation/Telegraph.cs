
public sealed class Telegraph
{
    private readonly RingQueue<string> messages
        = new RingQueue<string>(16);

    public int Count => messages.Count;

    // Send a message
    public void SendMessage(string message)
    {
        if (!string.IsNullOrEmpty(message))
        {
            messages.Enqueue(message);
        }
    }

    // Read the next message
    public string ReadMessage()
    {
        if (messages.Count == 0)
        {
            return null;
        }

        return messages.Dequeue();
    }

    // Check for waiting messages
    public bool HasMessages()
    {
        return messages.Count > 0;
    }
}
