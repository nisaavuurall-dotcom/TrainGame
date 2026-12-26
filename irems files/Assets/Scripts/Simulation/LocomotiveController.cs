using UnityEngine;
using UnityEngine.Splines;

public class LocomotiveController : MonoBehaviour
{
    [SerializeField]
    private SplineContainer track;

    [SerializeField]
    private float speed = 3f;

    [SerializeField]
    private float distance = 2.5f;
    public float Distance => distance;
    private float trackLength;
    private void Start()
    {
        trackLength = track.CalculateLength();
    }
    private void Update()
    {
        distance = Mathf.Min(distance + speed * Time.deltaTime, trackLength);
        float t = Mathf.Clamp01(distance / trackLength);
        Vector3 position = track.EvaluatePosition(t);
        position.y += 0.5f;

        transform.position = position;
        Vector3 direction = track.EvaluateTangent(t);

        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}