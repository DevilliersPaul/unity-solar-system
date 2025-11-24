using System.Collections.Generic;
using UnityEngine;

public class GravitationalField : MonoBehaviour
{
    [SerializeField] private List<Verlet> objects = new();
    const float G = 6.67430e-11f;

    public Vector3 ComputeTotalGravitationalAcceleration(Vector3 bodyPosition, GameObject toIgnore)
    {
        Vector3 totalAcceleration = Vector3.zero;

        foreach (Verlet obj in objects)
        {
          if(obj != null)
          {
              if (obj.gameObject != toIgnore)
              {
                  Vector3 distance = (obj.transform.position * obj.ua) - (bodyPosition * obj.ua);

                  Vector3 acceleration = G * obj.mass * obj.ma * (distance / Mathf.Pow(distance.magnitude, 3));
                  totalAcceleration += acceleration;
              }
          }
        }
        return totalAcceleration;
    }

    public void RegisterObject(Verlet obj)
    {
        if (!objects.Contains(obj))
        {
            objects.Add(obj);
        }
    }
}
