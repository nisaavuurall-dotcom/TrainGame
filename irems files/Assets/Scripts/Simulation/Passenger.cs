
public sealed class Passenger
{
    public int Id { get; private set; }

    public string Destination { get; private set; }

    public bool IsCancelled { get; private set; }

    public float Patience { get; private set; }

    public Passenger(int id, string destination)
    {
        Reset(id, destination);
    }

    public void Reset(
        int id, string destination, float patience = 10f)
    {
        Id = id;
        Destination = destination;
        IsCancelled = false;
        Patience = patience;
    }

    public void Tick(float deltaTime)
    {
        if (IsCancelled)
            return;

        Patience -= deltaTime;

        if (Patience <= 0f)
        {
            Patience = 0f;
            Cancel();
        }
    }

    public void Cancel()
    {
        IsCancelled = true;
    }
}
