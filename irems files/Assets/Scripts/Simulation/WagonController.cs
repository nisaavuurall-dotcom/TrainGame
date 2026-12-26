
using UnityEngine;
using UnityEngine.Splines;

public class WagonController : MonoBehaviour
{
    [SerializeField]
    private LocomotiveController locomotive;

    [SerializeField]
    private SplineContainer track;

    [SerializeField]
    private float spacing = 2.5f;

    private float trackLength;

    public float Distance { get; private set; }

    public void SetSpacing(float value)
    {
        spacing = value;
    }

    private void Start()
    {
        trackLength = track.CalculateLength();
    }

    public void FollowLocomotive()
    {
        FollowDistance(locomotive.Distance);
    }

    public void FollowDistance(float previousDistance)
    {
        Distance = previousDistance - spacing;

        float t = Mathf.Clamp01(Distance / trackLength);

        Vector3 position = track.EvaluatePosition(t);

        position.y += 0.5f;

        transform.position = position;

        Vector3 direction = track.EvaluateTangent(t);

        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.rotation =
                Quaternion.LookRotation(direction);
        }
    }
}
