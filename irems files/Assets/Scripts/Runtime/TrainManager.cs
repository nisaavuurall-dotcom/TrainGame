
using UnityEngine;

public class TrainManager : MonoBehaviour
{
    [SerializeField] private WagonController[] wagons;
    [SerializeField] private float spacing = 2.5f;

    private TrainChain trainChain;
    private TrainChain detachedChain;

    private void Awake()
    {
        trainChain = new TrainChain();

        foreach (WagonController wagon in wagons)
        {
            if (wagon != null)
            {
                trainChain.AttachWagon(wagon);
            }
        }

        UpdateWagonSpacing();

        Debug.Log("Total wagons: " + trainChain.Count);
    }

    private void UpdateWagonSpacing()
    {
        var node = trainChain.Head;

        while (node != null)
        {
            node.Value.SetSpacing(spacing);
            node = node.Next;
        }
    }

    // Attach a new wagon
    public void AttachWagon(WagonController wagon)
    {
        if (wagon == null)
            return;

        var node = trainChain.Head;

        while (node != null)
        {
            if (node.Value == wagon)
                return;

            node = node.Next;
        }

        trainChain.AttachWagon(wagon);
        wagon.enabled = true;

        UpdateWagonSpacing();
    }

    // Insert a wagon after another wagon
    public void InsertWagon(
        DLNode<WagonController> node,
        WagonController wagon)
    {
        if (node == null || wagon == null)
            return;

        var current = trainChain.Head;
        bool found = false;

        while (current != null)
        {
            if (current.Value == wagon)
                return;

            if (current == node)
                found = true;

            current = current.Next;
        }

        if (!found)
            return;

        trainChain.InsertWagon(node, wagon);
        wagon.enabled = true;

        UpdateWagonSpacing();
    }

    // Detach the last wagon
    [ContextMenu("Detach Last Wagon")]
    public void DetachLastWagon()
    {
        if (!Application.isPlaying || trainChain == null)
            return;

        if (trainChain.Tail == null)
            return;

        var last = trainChain.Tail;

        last.Value.enabled = false;

        trainChain.DetachWagon(last);

        UpdateWagonSpacing();

        Debug.Log("Total wagons: " + trainChain.Count);
    }

    // Reverse wagon order
    [ContextMenu("Reverse Train")]
    public void ReverseTrain()
    {
        if (!Application.isPlaying || trainChain == null)
            return;

        trainChain.ReverseTrain();

        UpdateWagonSpacing();

        Debug.Log("Train reversed");
    }

    [ContextMenu("Split Train")]
    public void SplitTrain()
    {
        if (!Application.isPlaying || trainChain == null)
            return;

        if (trainChain.Count < 2)
            return;

        if (detachedChain != null && detachedChain.Count > 0)
            return;

        detachedChain = trainChain.SplitAfter(trainChain.Head);

        var node = detachedChain.Head;

        while (node != null)
        {
            node.Value.enabled = false;
            node = node.Next;
        }

        UpdateWagonSpacing();

        Debug.Log("Main train: " + trainChain.Count);
        Debug.Log("Detached train: " + detachedChain.Count);
    }

    [ContextMenu("Join Train")]
    public void JoinTrain()
    {
        if (!Application.isPlaying || trainChain == null)
            return;

        if (detachedChain == null || detachedChain.Count == 0)
            return;

        var node = detachedChain.Head;

        while (node != null)
        {
            node.Value.enabled = true;
            node = node.Next;
        }

        trainChain.JoinTrain(detachedChain);

        detachedChain = null;

        UpdateWagonSpacing();

        Debug.Log("Trains joined");
        Debug.Log("Total wagons: " + trainChain.Count);
    }

    private void LateUpdate()
    {
        if (trainChain == null || trainChain.Head == null)
            return;

        var node = trainChain.Head;

        node.Value.FollowLocomotive();

        node = node.Next;

        while (node != null)
        {
            node.Value.FollowDistance(
                node.Prev.Value.Distance
            );

            node = node.Next;
        }
    }

}
