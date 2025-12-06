using UnityEngine;

public class MagneticField : MonoBehaviour
{
    const float u0 = 4f * Mathf.PI * 1e-7f;

    public float angle;

    public float magneticMomentMagnitude = 8e22f;

    public Vector3 dipoleDirection = Vector3.up;

    private Vector3 m;

    void Start()
    {
        dipoleDirection.Normalize();
        m = dipoleDirection * magneticMomentMagnitude;
    }

    public Vector3 ComputePotentialVector(Vector3 r)
    {
        return ComputeCoeff(r.magnitude) * Vector3.Cross(m, r);
    }

    public Vector3 ComputeMagneticField(Vector3 r)
    {
        float coeff = ComputeCoeff(r.magnitude);
        float mNorm = m.magnitude;

        double x = coeff * 2 * mNorm * Mathf.Cos(angle);
        double y = coeff * mNorm * Mathf.Sin(angle);
        double z = 0;

        return new Vector3((float)x, (float)y, (float)z);
    }

    private float ComputeCoeff(float dist)
    {
        return u0 / (4 * Mathf.PI * Mathf.Pow(dist, 3));
    }
}
