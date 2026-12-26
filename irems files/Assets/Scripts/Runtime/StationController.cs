
using UnityEngine;

public class StationController : MonoBehaviour
{
    private PlatformQueue platformQueue;
    private ObjectPool<Passenger> passengerPool;

    private int nextPassengerId = 1;
    private Passenger lastPassenger;
    [SerializeField] private float passengerPatience = 10f;

    private void Awake()
    {
        platformQueue = new PlatformQueue();

        passengerPool = new ObjectPool<Passenger>(
            () => new Passenger(0, ""), 16
        );
    }

    [ContextMenu("Add Passenger")]
    public void AddPassenger()
    {
        if (!Application.isPlaying)
            return;

        Passenger passenger = passengerPool.Get();

        passenger.Reset(
    nextPassengerId, "Next Station", passengerPatience
);

        nextPassengerId++;

        platformQueue.Enqueue(passenger);

        lastPassenger = passenger;

        Debug.Log("Passenger added: " + passenger.Id);
        Debug.Log("Pool available: " + passengerPool.Count);
    }

    [ContextMenu("Board Passenger")]
    public void BoardPassenger()
    {
        if (!Application.isPlaying)
            return;

        Passenger passenger =
            platformQueue.BoardNext(ReturnPassenger);

        if (passenger == null)
        {
            Debug.Log("No passengers waiting");
            Debug.Log("Pool available: " + passengerPool.Count);
            return;
        }

        Debug.Log("Passenger boarded: " + passenger.Id);

        ReturnPassenger(passenger);

        Debug.Log("Pool available: " + passengerPool.Count);
    }

    [ContextMenu("Cancel Last Passenger")]
    public void CancelLastPassenger()
    {
        if (!Application.isPlaying || lastPassenger == null)
            return;

        platformQueue.CancelPassenger(lastPassenger);

        Debug.Log("Passenger cancelled: " + lastPassenger.Id);

        lastPassenger = null;
    }

    private void ReturnPassenger(Passenger passenger)
    {
        if (lastPassenger == passenger)
        {
            lastPassenger = null;
        }

        passengerPool.Release(passenger);
    }
    private void Update()
    {
        platformQueue.Tick(Time.deltaTime);
    }
}
