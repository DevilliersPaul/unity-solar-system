using System.Collections.Generic;
using UnityEngine;

public class Verlet : MonoBehaviour
{
    [SerializeField] private Vector3 initialVelocity;
    public float mass;
    public GravitationalField gravitationalField;
    public SelectObject selectObj;


    private Vector3 previousAcc = Vector3.zero;
    private Vector3 currentAcc = Vector3.zero;

    const float timeStep = 36000f;

    [HideInInspector] public float ua = 1.495978707e11f;
    [HideInInspector] public float ma = 5.972e24f;
    [HideInInspector] public float va = 1e+3f;

    void Update()
    {
        previousAcc = currentAcc;
        currentAcc = gravitationalField.ComputeTotalGravitationalAcceleration(transform.position, gameObject);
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
}
