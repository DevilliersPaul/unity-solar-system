using System.Collections.Generic;
using UnityEngine;

public class Verlet : MonoBehaviour
{
    public float mass;
    [SerializeField] private Vector3 initialVelocity;

    [SerializeField] private List<Verlet> objects = new List<Verlet>();
    const float G = 6.67430e-11f; // Gravitational constant

    const float timeStep = 36000f;

    Vector3 previousAcc = Vector3.zero;
    Vector3 currentAcc = Vector3.zero;

    const float ua = 1.495978707e11f;
    const float ma = 5.972e24f;
    const float va = 1e+3f;

    void Update()
    {
        ComputeTotalGravitationalAcceleration(gameObject.transform.position);
        initialVelocity = ComputeNextSpeed();
        initialVelocity /= va;
        gameObject.transform.position = ComputeNextPosition();
        gameObject.transform.position /= ua;
    }

    Vector3 ComputeNextPosition()
    {
        return gameObject.transform.position * ua + (timeStep * va * initialVelocity) + (previousAcc * Mathf.Pow(timeStep, 2) / 2);
    }

    Vector3 ComputeNextSpeed()
    {
        return (initialVelocity * va) + (0.5f * timeStep * (previousAcc + currentAcc));

    }

    public void ComputeTotalGravitationalAcceleration(Vector3 bodyPosition)
    {
        Vector3 totalAcceleration = Vector3.zero;

        foreach (var obj in objects)
        {
            Vector3 distance = (obj.transform.position * ua) - (bodyPosition * ua);

            Vector3 acceleration = G * obj.mass * ma * (distance / Mathf.Pow(distance.magnitude, 3));
            totalAcceleration += acceleration;
        }
        previousAcc = currentAcc;
        currentAcc = totalAcceleration;
    }
}
