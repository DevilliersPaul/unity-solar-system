using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GravitationalField : MonoBehaviour
{
    private SolarSystemManager solarSystemManager;

    private float ua;
    private double G;
    private float ma;

    private void Start()
    {
        solarSystemManager = SolarSystemManager.instance;

        ua = solarSystemManager.astronomicUnit;
        ma = solarSystemManager.astronomicMass;
        G = solarSystemManager.GetGravitationnalConst();
    }

    public Vector3 ComputeGravitationalAcceleration(Vector3 bodyPosition, GameObject toIgnore)
    {
        Vector3 totalAcceleration = Vector3.zero;

        foreach (Verlet obj in solarSystemManager.astralObjects)
        {
            if (obj == null)
                continue;

            if (obj.gameObject == toIgnore)
                continue;

            Vector3 distance = (obj.transform.position * ua) - (bodyPosition *ua);

            Vector3 acceleration = (float)G * obj.GetMass() * ma * (distance / Mathf.Pow(distance.magnitude, 3));

            totalAcceleration += acceleration;
        }

        return totalAcceleration;
    }
    public Vector3 ComputeGravitationalFieldAcceleration(Vector3 bodyPosition, GameObject toIgnore)
    {
        double distanceX;
        double distanceY;
        double distanceZ;

        double accelerationX = 0;
        double accelerationY = 0; 
        double accelerationZ = 0;

        foreach (Verlet obj in solarSystemManager.astralObjects)
        {
            if (obj == null)
                continue;

            if (obj.gameObject == toIgnore)
                continue;
            
            distanceX = (obj.transform.position.x * ua) - (bodyPosition.x * ua);
            distanceY = (obj.transform.position.y * ua) - (bodyPosition.y * ua);
            distanceZ = (obj.transform.position.z * ua) - (bodyPosition.z * ua);

            Vector3 distance = new((float)distanceX, (float)distanceY, (float)distanceZ);

            double distanceTestX = distanceX / Mathf.Pow(distance.magnitude, 3);
            double distanceTestY = distanceY / Mathf.Pow(distance.magnitude, 3);
            double distanceTestZ = distanceZ / Mathf.Pow(distance.magnitude, 3);

            accelerationX += G * obj.GetMass() * ma * distanceTestX;
            accelerationY += G * obj.GetMass() * ma * distanceTestY;
            accelerationZ += G * obj.GetMass() * ma * distanceTestZ;
        }

        Vector3 totalAcceleration = new((float)(accelerationX * 10e2), (float)(accelerationY * 10e2), (float)(accelerationZ * 10e2));
        return totalAcceleration;
    }

    public void RegisterObject(Verlet obj)
    {
        if (!solarSystemManager.astralObjects.Contains(obj))
        {
            solarSystemManager.astralObjects.Add(obj);
        }
    }
}
