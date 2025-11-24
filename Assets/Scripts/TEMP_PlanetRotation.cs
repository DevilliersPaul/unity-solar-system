using UnityEngine;

public class TEMP_PlanetRotation : MonoBehaviour
{
    public SelectObject obj;
    [SerializeField] private float speed;

    private void Update()
    {
        if(!obj.isMovingToObject)
        {
            transform.RotateAround(Vector3.zero, Vector3.up, speed * Time.deltaTime);
        }
    }
}