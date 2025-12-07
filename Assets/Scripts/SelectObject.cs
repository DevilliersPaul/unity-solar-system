using UnityEngine;
using UnityEngine.EventSystems;

public class SelectObject : MonoBehaviour
{
    [SerializeField] private SettingsMenu menu;
    [SerializeField] private Transform sunTransform = null;
    [SerializeField] private float freeLookCameraSensitivity = 50f;
    [SerializeField] private float freeLookCameraSpeed = 1f;
    [SerializeField] private float rotationSpeed = 30f;
    [SerializeField] private float rotateSpeed = 1f;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private AudioClip click;

    private AudioSource audioSource;

    private GameObject aimObject = null;

    private Quaternion initialRotation = Quaternion.identity;
    private Quaternion toRotation = Quaternion.identity;

    private Vector3 mousePosition = Vector3.zero;
    private Vector3 startPosition = Vector3.zero;
    private Vector3 destPosition = Vector3.zero;

    private bool isMoving = false;
    private bool isMovingToObject = false;
    private bool isObjectVisualized = false;
    private bool isRotating = false;
    private bool freeLook = true;

    private float movingProgress = 0f;
    private float rotationProgress = 0f;
    private float initialZoom = 3f;
    private float zoom = 0f;
    private float angleX = 0f;
    private float angleY = 0f;
    private float angleRotX = 0f;
    private float angleRotY = 0f;

    private void Start()
    {
        zoom = initialZoom;
        audioSource = GetComponent<AudioSource>();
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

        if (!isRotating && !isMoving)
        {
            if (Input.GetMouseButtonDown(0))
            {
                RaycastHit hit;
                if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit))
                {
                    if(hit.transform.gameObject != aimObject && hit.transform.GetComponent<SphereCollider>() && hit.transform.position != sunTransform.position)
                    {
                        ResetValues();
                        if (audioSource)
                            audioSource.PlayOneShot(click);

                        aimObject = hit.collider.gameObject;
                        SetStartRotation();
                        startPosition = transform.position;
                        isMovingToObject = true;
                        freeLook = false;
                    }
                }
                else
                {
                    if (!EventSystem.current.IsPointerOverGameObject())
                    {
                        ResetValues();
                    }
                }
            }
        }

        if (isMovingToObject)
        {
            SetFinalDestination();
        }

        if (isObjectVisualized)
        {
            if (aimObject.transform.GetComponent<SphereCollider>())
            {
                zoom -= Input.mouseScrollDelta.y;
                zoom = Mathf.Clamp(zoom, 2.5f, 10f);

                Vector3 sunToObjectPosition = (aimObject.transform.position - sunTransform.position).normalized;
                float distanceBetweenObjectAndSun = Vector3.Distance(aimObject.transform.position, sunTransform.position);
                distanceBetweenObjectAndSun += aimObject.transform.localScale.x * zoom;
                transform.position = sunTransform.position + (sunToObjectPosition * distanceBetweenObjectAndSun);
                transform.LookAt(aimObject.transform.position);

                RotateAroundObject();
            }
        }

        if(freeLook)
        {
            if (Input.GetMouseButtonDown(1))
            {
                mousePosition = Camera.main.ScreenToViewportPoint(Input.mousePosition);
                angleRotX = transform.rotation.eulerAngles.x;
                angleRotY = transform.rotation.eulerAngles.y;
            }
            if (Input.GetMouseButton(1))
            {
                Vector3 newMousePosition = Camera.main.ScreenToViewportPoint(Input.mousePosition);
                Vector3 mousePositionDiff = newMousePosition - mousePosition;
                angleRotX += -mousePositionDiff.y * freeLookCameraSensitivity;
                angleRotY += mousePositionDiff.x * freeLookCameraSensitivity;
                transform.rotation = Quaternion.Euler(angleRotX, angleRotY, 0f);
                mousePosition = newMousePosition;
            }

            if(Input.GetKey(KeyCode.W))
            {
                transform.Translate(Vector3.forward * freeLookCameraSpeed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.S))
            {
                transform.Translate(Vector3.back * freeLookCameraSpeed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.A))
            {
                transform.Translate(Vector3.left * freeLookCameraSpeed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.D))
            {
                transform.Translate(Vector3.right * freeLookCameraSpeed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.E))
            {
                transform.Translate(Vector3.up * freeLookCameraSpeed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.Q))
            {
                transform.Translate(Vector3.down * freeLookCameraSpeed * Time.deltaTime);
            }
        }
    }

    private void SetFinalDestination()
    {
        if (aimObject.transform.GetComponent<SphereCollider>())
        {
            Vector3 sunToObjectPosition = (aimObject.transform.position - sunTransform.position).normalized;
            float distanceBetweenObjectAndSun = Vector3.Distance(aimObject.transform.position, sunTransform.position);
            distanceBetweenObjectAndSun += aimObject.transform.localScale.x * 3f;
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
        movingProgress += moveSpeed * Time.deltaTime;
        transform.position = Vector3.Slerp(startPosition, destPosition, movingProgress);
        transform.LookAt(aimObject.transform.position);

        if (movingProgress >= 1f)
        {
            isMoving = false;
            movingProgress = 0f;
            isMovingToObject = false;
            isObjectVisualized = true;
            menu.SetPlanetInfosVisible(true);
            menu.SetPlanetInfosVariables(aimObject);
        }
    }

    private void RotateAroundObject()
    {
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            angleX += rotationSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            angleX -= rotationSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            angleY += rotationSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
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
        freeLook = true;
        aimObject = null;
        menu.SetPlanetInfosVisible(false);
    }
}