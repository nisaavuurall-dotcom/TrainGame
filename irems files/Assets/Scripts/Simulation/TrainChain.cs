
public sealed class TrainChain
{
    private readonly DoublyLinkedList<WagonController> chain
        = new DoublyLinkedList<WagonController>();

    public int Count => chain.Count;

    public DLNode<WagonController> Head => chain.Head;

    public DLNode<WagonController> Tail => chain.Tail;

    // Attach a wagon
    public DLNode<WagonController> AttachWagon(WagonController wagon)
    {
        return chain.AddLast(wagon);
    }

    // Insert a wagon
    public DLNode<WagonController> InsertWagon(
        DLNode<WagonController> node,
        WagonController wagon)
    {
        return chain.InsertAfter(node, wagon);
    }

    // Remove a wagon
    public void DetachWagon(DLNode<WagonController> node)
    {
        chain.Remove(node);
    }

    // Split the train
    public TrainChain SplitAfter(DLNode<WagonController> node)
    {
        TrainChain other = new TrainChain();

        other.chain.Concat(chain.SplitAfter(node));

        return other;
    }

    // Join two trains
    public void JoinTrain(TrainChain other)
    {
        if (other != null)
            chain.Concat(other.chain);
    }

    // Reverse wagon order
    public void ReverseTrain()
    {
        chain.Reverse();
    }
}
