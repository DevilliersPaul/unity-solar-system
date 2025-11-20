using UnityEditorInternal;
using UnityEngine;

public class ObjectInfos : MonoBehaviour
{
    [SerializeField] private string nameObject;
    [SerializeField] private string speed;
    [SerializeField] private string mass;

    private SphereCollider sphereCollider;

    private void Start()
    {
        sphereCollider = GetComponent<SphereCollider>();
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }

    public string GetName()
    {
        return nameObject;
    }

    public string GetSpeed()
    {
        return speed;
    }
    public string GetMass()
    {
        return mass;
    }
    public float GetRadius()
    {
        return sphereCollider.radius;
    }
}