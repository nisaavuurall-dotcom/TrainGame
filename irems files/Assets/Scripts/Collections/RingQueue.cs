public class RingQueue<T>
{
    // Verileri tutan dizi
    private T[] items;

    // Kuyruğun başı
    private int head;

    // Kuyruğun sonuna eleman eklenecek yer
    private int tail;

    // Kuyrukta kaç eleman var
    private int count;
    // COUNT - Kuyruktaki eleman sayısını gösterir
    public int Count
    {
        get
        {
            return count;
        }
    }

    // CONSTRUCTOR
    public RingQueue(int capacity)
    {
        if (capacity < 1)
        {
            capacity = 1;
        }

        items = new T[capacity];

        head = 0;
        tail = 0;
        count = 0;
    }
    // ENQUEUE - Kuyruğun sonuna eleman ekler
    public void Enqueue(T value)
    {
        // kuyruk doluysa  önce kapasiteyi büyüt
           if (count==items.Length)
        {
            Grow();
        }
        items[tail] = value;

        tail = (tail + 1) % items.Length;

        count++;
    }
    // GROW - Kuyruk dolunca kapasiteyi 2 katına çıkarır
    private void Grow()
    {
        T[] newItems = new T[items.Length * 2];

        for (int i = 0; i < count; i++)
        {
            newItems[i] = items[(head + i) % items.Length];
        }

        items = newItems;

        head = 0;
        tail = count;
    }
    public bool TryDequeue(out T value)
    {
        if (count == 0)
        {
            value = default;
            return false;
        }

        value = items[head];

        items[head] = default;

        head = (head + 1) % items.Length;

        count--;

        return true;
    }
    // DEQUEUE - Kuyruğun ilk elemanını çıkarır
    public T Dequeue()
    {
        if (TryDequeue(out T value))
        {
            return value;
        }

        throw new System.InvalidOperationException(
            "Queue is empty."
        );
    }
    // PEEK - İlk elemanı silmeden gösterir
public bool TryPeek(out T value)
{
    if (count == 0)
    {
        value = default;
        return false;
    }

    value = items[head];

    return true;
}
}
