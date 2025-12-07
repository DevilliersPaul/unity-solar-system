using Unity.VisualScripting;
using UnityEngine;

public class Verlet : MonoBehaviour
{
    [SerializeField] private float mass;
    [SerializeField] private Vector3 initialVelocity;
    [SerializeField] private float positionMultiplier = 1f;
    [SerializeField] private float trailTime;

    /////////////
    private Vector3 currentVelocity;
    private float previousTrailTime = 0f;
    private Vector3 previousAcc = Vector3.zero;
    private Vector3 currentAcc = Vector3.zero;
    private TrailRenderer trailRenderer;
    private Vector3 realPosition;
    private SolarSystemManager solarSystemManager;

    private Vector3 initialPosition;

    private void Awake()
    {
        trailRenderer = GetComponent<TrailRenderer>();

        if (trailRenderer)
        {
            trailRenderer.endWidth = 0.004f;
            trailRenderer.startWidth = transform.localScale.x;
            trailRenderer.startWidth = Mathf.Clamp(trailRenderer.startWidth, 0f, 0.1f);
            trailRenderer.minVertexDistance = 0.01f;
            trailRenderer.enabled = false;
        }
    }

    private void Start()
    {
        solarSystemManager = SolarSystemManager.instance;

        realPosition = transform.position * solarSystemManager.astronomicUnit;
        transform.position = realPosition / solarSystemManager.astronomicUnit * positionMultiplier;

        currentVelocity = initialVelocity;
        initialPosition = transform.position;

        if(trailRenderer)
            trailRenderer.enabled = true;
    }

    void Update()
    {
        previousAcc = currentAcc;
        currentAcc = solarSystemManager.gravitationalField.ComputeGravitationalAcceleration(realPosition / solarSystemManager.astronomicUnit, gameObject);
        currentVelocity = ComputeNextSpeed();
        currentVelocity /= solarSystemManager.astronomicVelocity;
        realPosition = ComputeNextPosition();
        transform.position = (realPosition / solarSystemManager.astronomicUnit) * positionMultiplier;

        if(trailRenderer)
        {
            if (trailRenderer.enabled)
            {
                if(Mathf.Abs(previousTrailTime - trailTime) > 0.001f || Mathf.Abs(trailRenderer.time - trailTime) > 0.001f)
                {
                    trailRenderer.time = trailTime;
                }

                previousTrailTime = trailTime;
            }

            trailRenderer.enabled = true;
        }
    }

    Vector3 ComputeNextPosition()
    {
        return realPosition + (solarSystemManager.timeStep * solarSystemManager.astronomicVelocity * currentVelocity) + (previousAcc * Mathf.Pow(solarSystemManager.timeStep, 2) / 2);
    }

    Vector3 ComputeNextSpeed()
    {
        return (currentVelocity * solarSystemManager.astronomicVelocity) + (0.5f * solarSystemManager.timeStep * (previousAcc + currentAcc));
    }

    public float GetMass()
    {
        return mass;
    }

    public void SetMass(float newMass)
    {
        mass = newMass;
    }

    public void SetInitialVelocity(Vector3 newVelocity)
    {
        initialVelocity = newVelocity;
    }

    public float GetSpeed()
    {
        return initialVelocity.magnitude;
    }

    public void Reinitialize()
    {
        if(trailRenderer)
        {
            trailRenderer.time = 0f;
            trailRenderer.enabled = false;
        }

        previousAcc = Vector3.zero;
        currentAcc = Vector3.zero;
        currentVelocity = initialVelocity;
        transform.position = initialPosition / positionMultiplier;
        realPosition = transform.position * solarSystemManager.astronomicUnit;
    }
}