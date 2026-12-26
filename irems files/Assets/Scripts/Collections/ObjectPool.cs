
using System;

public sealed class ObjectPool<T> where T : class
{
    private readonly ArrayStack<T> pool;
    private readonly Func<T> createObject;

    public int Count => pool.Count;

    public ObjectPool(Func<T> factory, int capacity = 16)
    {
        createObject = factory;
        pool = new ArrayStack<T>(capacity);

        for (int i = 0; i < capacity; i++)
        {
            pool.Push(createObject());
        }
    }

    // Get an object from the pool
    public T Get()
    {
        if (pool.TryPop(out T item))
        {
            return item;
        }

        return createObject();
    }

    // Return an object to the pool
    public void Release(T item)
    {
        if (item != null)
        {
            pool.Push(item);
        }
    }
}
