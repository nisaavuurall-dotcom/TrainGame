
public sealed class DLNode<T>
{
    public T Value;
    public DLNode<T> Prev;
    public DLNode<T> Next;

    public DLNode(T value)
    {
        Value = value;
    }
}
