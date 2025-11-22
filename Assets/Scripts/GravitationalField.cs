using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GravitationalField : MonoBehaviour
{
    [SerializeField] private List<Verlet> objects = new List<Verlet>();
    const float G = 6.67430e-11f; // Gravitational constant

    public Vector3 ComputeTotalGravitationalAcceleration(Vector3 bodyPosition)
    {   
        Vector3 totalAcceleration = Vector3.zero;

        foreach (var obj in objects)
        {
            if(obj.transform.position != bodyPosition)
            {
                Vector3 distance = obj.transform.position - bodyPosition;
                float mass = obj.GetComponent<Verlet>().mass;

                Vector3 acceleration = G * mass * (distance / Mathf.Pow(distance.magnitude, 3));
                totalAcceleration += acceleration;
            }
        }
        return totalAcceleration;
    }
}
