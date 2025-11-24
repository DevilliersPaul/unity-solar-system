using UnityEngine;

public class SelectObject : MonoBehaviour
{
    [Min(1f)] [SerializeField] private float moveSpeed = 1f;
    [Min(1f)] [SerializeField] private float rotateSpeed = 1f;

    private bool isMoving = false;
    private float movingProgress = 0f;
    private Vector3 startPosition = Vector3.zero;
    private Vector3 destPosition = Vector3.zero;

    private bool isRotating = false;
    private Quaternion toRotation = Quaternion.identity;
    private Quaternion initialRotation = Quaternion.identity;
    private float rotationProgress = 0f;

    private GameObject aimObject = null;
    public Transform sunTransform = null;

    public bool isObjectVisualized = false;
    public bool isMovingToObject = false;

    private float zoom = 3f;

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
                    isObjectVisualized = false;
                    aimObject = hit.collider.gameObject;
                    SetRotationAndMovement();
                    isMovingToObject = true;
                }
            }
        }

        if(isObjectVisualized)
        {
            if (aimObject.transform.TryGetComponent<ObjectInfos>(out ObjectInfos objectInfos))
            {
                if(Input.mouseScrollDelta.y > 0f)
                {
                    zoom -= 0.1f;
                }
                else if(Input.mouseScrollDelta.y < 0f)
                {
                    zoom += 0.1f;
                }

                Vector3 sunToObjectPosition = (aimObject.transform.position - sunTransform.position).normalized;
                float distanceBetweenObjectAndSun = Vector3.Distance(aimObject.transform.position, sunTransform.position);
                distanceBetweenObjectAndSun += objectInfos.GetRadius() * zoom;
                transform.position = sunTransform.position + (sunToObjectPosition * distanceBetweenObjectAndSun);
                transform.LookAt(aimObject.transform.position);
            }
        }

        if(Input.GetMouseButtonDown(01))
        {
            isObjectVisualized = false;
        }
    }

    private void SetRotationAndMovement()
    {
        if (aimObject.transform.TryGetComponent<ObjectInfos>(out ObjectInfos objectInfos))
        {
            Vector3 direction = (aimObject.transform.position - transform.position).normalized;
            initialRotation = transform.rotation;
            toRotation = Quaternion.LookRotation(direction);
            isRotating = true;

            startPosition = transform.position;
            Vector3 sunToObjectPosition = (aimObject.transform.position - sunTransform.position).normalized;
            float distanceBetweenObjectAndSun = Vector3.Distance(aimObject.transform.position, sunTransform.position);
            distanceBetweenObjectAndSun += objectInfos.GetRadius() * 3f;
            destPosition = sunTransform.position + (sunToObjectPosition * distanceBetweenObjectAndSun);
        }
    }

    private void Rotate()
    {
        rotationProgress += rotateSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Slerp(initialRotation, toRotation, rotationProgress);
        if (rotationProgress >= 1f)
        {
            isRotating = false;
            rotationProgress = 0f;
            isMoving = true;
        }
    }

    private void Move()
    {
        movingProgress += moveSpeed * Time.deltaTime;
        transform.position = Vector3.Slerp(startPosition, destPosition, movingProgress);
        transform.LookAt(aimObject.transform.position);

        if (movingProgress >= 1f)
        {
            isMoving = false;
            movingProgress = 0f;
            isMovingToObject = false;
            isObjectVisualized = true;
        }
    }
}