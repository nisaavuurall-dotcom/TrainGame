
using System;

public sealed class PlatformQueue
{
    private readonly RingQueue<Passenger> queue
        = new RingQueue<Passenger>(16);

    public int Count => queue.Count;

    public void Enqueue(Passenger passenger)
    {
        if (passenger != null)
        {
            queue.Enqueue(passenger);
        }
    }

    public void Tick(float deltaTime)
    {
        int count = queue.Count;

        for (int i = 0; i < count; i++)
        {
            Passenger passenger = queue.Dequeue();

            passenger.Tick(deltaTime);

            queue.Enqueue(passenger);
        }
    }

    public Passenger BoardNext(
        Action<Passenger> onCancelled = null)
    {
        while (queue.Count > 0)
        {
            Passenger passenger = queue.Dequeue();

            if (!passenger.IsCancelled)
            {
                return passenger;
            }

            onCancelled?.Invoke(passenger);
        }

        return null;
    }

    public void CancelPassenger(Passenger passenger)
    {
        if (passenger != null)
        {
            passenger.Cancel();
        }
    }
}
