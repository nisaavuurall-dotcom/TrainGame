
using UnityEngine;

public class TelegraphController : MonoBehaviour
{
    private Telegraph telegraph;

    private void Awake()
    {
        telegraph = new Telegraph();
    }

    // Send test messages
    [ContextMenu("Send Messages")]
    public void SendMessages()
    {
        if (!Application.isPlaying)
            return;

        telegraph.SendMessage("Storm approaching");
        telegraph.SendMessage("Train arrived");
        telegraph.SendMessage("Cargo ready");

        Debug.Log("Messages sent: 3");
        Debug.Log("Waiting messages: " + telegraph.Count);
    }

    // Read the next message
    [ContextMenu("Read Message")]
    public void ReadMessage()
    {
        if (!Application.isPlaying)
            return;

        if (!telegraph.HasMessages())
        {
            Debug.Log("No messages waiting");
            return;
        }

        string message = telegraph.ReadMessage();

        Debug.Log("Telegraph: " + message);
        Debug.Log("Waiting messages: " + telegraph.Count);
    }
}
