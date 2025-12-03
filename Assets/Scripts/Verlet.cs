using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Verlet : MonoBehaviour
{
    public Vector3 initialVelocity;
    public float mass;
    public GravitationalField gravitationalField;

    public float positionMultiplier = 1f;
    public float trailTime;
    private float previousTrailTime = 0f;

    private Vector3 previousAcc = Vector3.zero;
    private Vector3 currentAcc = Vector3.zero;

    const float timeStep = 3600f;

    [HideInInspector] public float ua = 1.495978707e11f;
    [HideInInspector] public float ma = 5.972e24f;
    [HideInInspector] public float va = 1e+3f;

    private TrailRenderer trailRenderer;

    private Vector3 realPosition;

    private void Awake()
    {
        realPosition = transform.position * ua;
        transform.position = realPosition / ua * positionMultiplier;
    }

    private void Start()
    {
        trailRenderer = GetComponent<TrailRenderer>();
        if (trailRenderer)
        {
            trailRenderer.endWidth = 0.004f;
            trailRenderer.startWidth = transform.localScale.x;
            trailRenderer.startWidth = Mathf.Clamp(trailRenderer.startWidth, 0f, 0.1f);
            trailRenderer.minVertexDistance = 0.01f;
        }
    }

    void Update()
    {
        previousAcc = currentAcc;
        currentAcc = gravitationalField.ComputeGravitationalAcceleration(realPosition / ua, gameObject);
        initialVelocity = ComputeNextSpeed();
        initialVelocity /= va;
        realPosition = ComputeNextPosition();
        transform.position = (realPosition / ua) * positionMultiplier;

        if (trailRenderer)
        {
            if(Mathf.Abs(previousTrailTime - trailTime) > 0.001f)
            {
                trailRenderer.time = trailTime;
            }

            previousTrailTime = trailTime;
        }
    }

    Vector3 ComputeNextPosition()
    {
        return realPosition + (timeStep * va * initialVelocity) + (previousAcc * Mathf.Pow(timeStep, 2) / 2);
    }

    Vector3 ComputeNextSpeed()
    {
        return (initialVelocity * va) + (0.5f * timeStep * (previousAcc + currentAcc));
    }
}
