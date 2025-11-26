using UnityEngine;

public class PlanetLocalRotation : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Vector3 rotAxis;

    private void Update()
    {
        transform.Rotate(rotAxis, speed * Time.deltaTime, Space.Self);
    }
}
