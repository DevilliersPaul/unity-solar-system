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
    [SerializeField] private Transform sunTransform = null;

    private bool isObjectVisualized = false;
    [HideInInspector] public bool isMovingToObject = false;

    private float initialZoom = 3f;
    private float zoom = 0f;
    private float angleX = 0f;
    private float angleY = 0f;
    [SerializeField] private float rotationSpeed = 30f;

    private void Start()
    {
        zoom = initialZoom;        
    }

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
            if (Input.GetMouseButtonDown(0))
            {
                RaycastHit hit;
                if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit))
                {
                    if (hit.transform.TryGetComponent<ObjectInfos>(out ObjectInfos objectInfos))
                    {
                        ResetValues();
                        aimObject = hit.collider.gameObject;
                        SetStartRotation();
                        startPosition = transform.position;

                        isMovingToObject = true;
                    }
                }
                else
                {
                    ResetValues();
                }
            }
        }

        if(isMovingToObject)
        {
            SetFinalDestination();
        }

        if (isObjectVisualized)
        {
            if (aimObject.transform.TryGetComponent<ObjectInfos>(out ObjectInfos objectInfos))
            {
                zoom -= Input.mouseScrollDelta.y;
                zoom = Mathf.Clamp(zoom, 2.5f, 10f);

                Vector3 sunToObjectPosition = (aimObject.transform.position - sunTransform.position).normalized;
                float distanceBetweenObjectAndSun = Vector3.Distance(aimObject.transform.position, sunTransform.position);
                distanceBetweenObjectAndSun += objectInfos.GetRadius() * zoom;
                Debug.Log(objectInfos.GetRadius());
                transform.position = sunTransform.position + (sunToObjectPosition * distanceBetweenObjectAndSun);
                transform.LookAt(aimObject.transform.position);

                RotateAroundObject();
            }
        }
    }

    private void SetFinalDestination()
    {
        if (aimObject.transform.TryGetComponent<ObjectInfos>(out ObjectInfos objectInfos))
        {
            Vector3 sunToObjectPosition = (aimObject.transform.position - sunTransform.position).normalized;
            float distanceBetweenObjectAndSun = Vector3.Distance(aimObject.transform.position, sunTransform.position);
            distanceBetweenObjectAndSun += objectInfos.GetRadius() * 3f;
            destPosition = sunTransform.position + (sunToObjectPosition * distanceBetweenObjectAndSun);
        }
    }

    private void SetStartRotation()
    {
        Vector3 direction = (aimObject.transform.position - transform.position).normalized;
        initialRotation = transform.rotation;
        toRotation = Quaternion.LookRotation(direction);
        isRotating = true;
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
        Debug.Log("Move");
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

    private void RotateAroundObject()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            angleX += rotationSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            angleX -= rotationSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            angleY += rotationSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            angleY -= rotationSpeed * Time.deltaTime;
        }

        transform.RotateAround(aimObject.transform.position, transform.up, angleX);
        transform.RotateAround(aimObject.transform.position, transform.right, angleY);
    }

    void ResetValues()
    {
        isObjectVisualized = false;
        angleX = 0f;
        angleY = 0f;
        zoom = initialZoom;
    }
}