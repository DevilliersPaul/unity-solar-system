using UnityEngine;

public class SelectObject : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float rotateSpeed = 1f;

    private bool isMoving = false;
    private float movingProgress = 0f;
    private Vector3 startPosition = Vector3.zero;
    private Vector3 destPosition = Vector3.zero;

    private bool isRotating = false;
    private Quaternion toRotation = Quaternion.identity;
    private float rotationProgress = 0f;


    private void Update()
    {
        if (isRotating)
        {
            Rotate();
        }
        if(isMoving)
        {
            Move();
        }

        if(!isRotating && !isMoving)
        {
            RaycastHit hit;
            if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit))
            {
                if (hit.transform != null && Input.GetMouseButtonDown(0))
                {
                    SetRotationAndMovement(hit);
                }
            }
        }
    }

    private void SetRotationAndMovement(RaycastHit hit)
    {
        ObjectInfos objectInfos = hit.transform.GetComponent<ObjectInfos>();

        if (objectInfos != null)
        {
            Vector3 direction = (objectInfos.GetPosition() - transform.position).normalized;
            toRotation = Quaternion.LookRotation(direction);
            isRotating = true;

            startPosition = transform.position;
            float distance = Vector3.Distance(startPosition, objectInfos.GetPosition());
            distance -= objectInfos.GetRadius() * 2.5f;
            destPosition = startPosition + (direction * distance);
            isMoving = true;
        }
    }

    private void Rotate()
    {
        rotationProgress += rotateSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Slerp(transform.rotation, toRotation, rotationProgress);

        if (rotationProgress >= 1f)
        {
            isRotating = false;
            rotationProgress = 0f;
        }
    }

    private void Move()
    {
        movingProgress += moveSpeed * Time.deltaTime;
        transform.position = Vector3.Slerp(startPosition, destPosition, movingProgress);
        
        if (movingProgress >= 1f)
        {
            isMoving = false;
            movingProgress = 0f;
        }
    }
}