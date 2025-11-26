using System.Collections.Generic;
using UnityEngine;

public class GravitationalField : MonoBehaviour
{
    [SerializeField] private List<Verlet> objects = new();
    const double G = 6.67430e-11;

    public Vector3 ComputeTotalGravitationalAcceleration(Vector3 bodyPosition, GameObject toIgnore)
    {
        Vector3 totalAcceleration = Vector3.zero;

        foreach (Verlet obj in objects)
        {
            if(obj != null)
            {
                if (obj.gameObject != toIgnore)
                {
                    double distanceX, distanceY, distanceZ;
                    double accelerationX, accelerationY, accelerationZ;

                    distanceX = (obj.transform.position.x * obj.ua) - (bodyPosition.x * obj.ua);
                    distanceY = (obj.transform.position.y * obj.ua) - (bodyPosition.y * obj.ua);
                    distanceZ = (obj.transform.position.z * obj.ua) - (bodyPosition.z * obj.ua);

                    Vector3 distance = new Vector3((float)distanceX, (float)distanceY, (float)distanceZ);

                    double distanceTestX = distanceX / Mathf.Pow(distance.magnitude, 3);
                    double distanceTestY = distanceY / Mathf.Pow(distance.magnitude, 3);
                    double distanceTestZ = distanceZ / Mathf.Pow(distance.magnitude, 3);

                    accelerationX = G * obj.mass * obj.ma * distanceTestX;
                    accelerationY = G * obj.mass * obj.ma * distanceTestY;
                    accelerationZ = G * obj.mass * obj.ma * distanceTestZ;

                   // Debug.Log("accelerationX : " + (float)accelerationX);
                   // Debug.Log("accelerationY : " + (float)accelerationY);
                   // Debug.Log("accelerationZ : " + (float)accelerationZ);

                    Vector3 acceleration = new Vector3((float)accelerationX, (float)accelerationY, (float)accelerationZ);

                    totalAcceleration += acceleration;
                }
            }
        }
        return totalAcceleration;
    }
    public Vector3 ComputeGravitationalAcceleration(Vector3 bodyPosition, GameObject toIgnore)
    {
        double distanceX;
        double distanceY;
        double distanceZ;

        double accelerationX = 0;
        double accelerationY = 0; 
        double accelerationZ = 0;

        foreach (Verlet obj in objects)
        {
            if(obj != null)
            {
                if (obj.gameObject != toIgnore)
                {
                    //Debug.Log(obj.name);

                    distanceX = (obj.transform.position.x * obj.ua) - (bodyPosition.x * obj.ua);
                    distanceY = (obj.transform.position.y * obj.ua) - (bodyPosition.y * obj.ua);
                    distanceZ = (obj.transform.position.z * obj.ua) - (bodyPosition.z * obj.ua);

                    Vector3 distance = new Vector3((float)distanceX, (float)distanceY, (float)distanceZ);

                    double distanceTestX = distanceX / Mathf.Pow(distance.magnitude, 3);
                    double distanceTestY = distanceY / Mathf.Pow(distance.magnitude, 3);
                    double distanceTestZ = distanceZ / Mathf.Pow(distance.magnitude, 3);

                    accelerationX += G * obj.mass * obj.ma * distanceTestX;
                    accelerationY += G * obj.mass * obj.ma * distanceTestY;
                    accelerationZ += G * obj.mass * obj.ma * distanceTestZ;
                }
            }
        }

        Vector3 totalAcceleration = new Vector3((float)(accelerationX * 10e2), (float)(accelerationY * 10e2), (float)(accelerationZ * 10e2));
        //Debug.Log("result : " +  totalAcceleration);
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
