using System.Collections.Generic;
using UnityEngine;

public class VectorialField : MonoBehaviour
{
    [SerializeField] private bool ignoreSun = true;
    [SerializeField] private bool displayField = true;
    [SerializeField] private bool field3D = false;
    [SerializeField] private bool circularField = false;

    [Range(2, 20)]
    [SerializeField] private int density = 7;
    [Min(0f)]
    [SerializeField] private float vectorOffset = 4f;
    [Min(0f)]
    [SerializeField] private int nbCircles = 1;

    private List<GameObject> vectors = new();
    private Verlet verlet;
    private GameObject sun;

    private ObjectPool pool;
    private int lastDensity;
    private int lastNbCircles;
    private float lastOffset;
    private bool lastField3D;
    private bool lastCircularField;

    void Start()
    {
        verlet = GetComponent<Verlet>();
        pool = SolarSystemManager.instance.vectorPool;
        sun = GameObject.Find("Sun");

        density = 7;
        vectorOffset = 4;

        GenerateField();
        SaveSettings();
    }

    void Update()
    {
        if (DataChanged())
        {
            GenerateField();
        }
        else if (OffsetChanged())
        {
            UpdateArrowPositions();
        }
        else if(circularField && NbCirclesChanged())
        {
            ClearField();
            GenerateCircularField();
        }

        SaveSettings();

        if (!displayField)
        {
            HideField();
            return;
        }
        else
        {
            ShowField();
        }

        UpdateDirections();
    }

    private void GenerateCubicField()
    {
        float step = (density > 1) ? vectorOffset / (density - 1) : 0f;
        int created = 0;

        if (!field3D)
        {
            for (int x = 0; x < density; x++)
            {
                for (int z = 0; z < density; z++)
                {
                    Vector3 local = new(-vectorOffset / 2f + x * step,
                                        0f,
                                        -vectorOffset / 2f + z * step);
                    CreateArrow(local);
                    created++;
                }
            }
        }
        else
        {
            for (int x = 0; x < density; x++)
            {
                for (int y = 0; y < density; y++)
                {
                    for (int z = 0; z < density; z++)
                    {
                        Vector3 local = new(-vectorOffset / 2f + x * step,
                                            -vectorOffset / 2f + y * step,
                                            -vectorOffset / 2f + z * step);
                        CreateArrow(local);
                        created++;
                    }
                }
            }
        }
    }

    private void GenerateCircularField()
    {
        float radius = transform.lossyScale.x + vectorOffset;

        if (!field3D)
        {
            for (int r = 0; r < nbCircles; r++)
            {
                float R = radius * (r / (float)(Mathf.Max(1, nbCircles - 1)));

                for (int t = 0; t < density; t++)
                {
                    float theta = (t / (float)(density - 1)) * Mathf.PI * 2f;

                    float x = R * Mathf.Cos(theta);
                    float z = R * Mathf.Sin(theta);

                    Vector3 local = new(x, 0f, z);
                    CreateArrow(local);
                }
            }
        }
        else
        {
            for (int r = 0; r < nbCircles; r++)
            {
                float R = radius * (r / (float)(Mathf.Max(1, nbCircles - 1)));

                for (int t = 0; t < density; t++)
                {
                    float theta = Mathf.PI * (t / (float)(density - 1));

                    for (int p = 0; p < density; p++)
                    {
                        float phi = 2f * Mathf.PI * (p / (float)(density - 1));

                        float x = R * Mathf.Sin(theta) * Mathf.Cos(phi);
                        float y = R * Mathf.Cos(theta);
                        float z = R * Mathf.Sin(theta) * Mathf.Sin(phi);

                        Vector3 local = new(x, y, z);
                        CreateArrow(local);
                    }
                }
            }
        }
    }

    private void GenerateField()
    {
        ClearField();

        if(circularField)
            GenerateCircularField();
        else 
            GenerateCubicField();
    }

    private void UpdateCircularArrowPositions()
    {
        float radius = transform.lossyScale.x + vectorOffset;
        int index = 0;

        if (!field3D)
        {
            for (int r = 0; r < nbCircles; r++)
            {
                float R = radius * (r / (float)(Mathf.Max(1, nbCircles - 1)));

                for (int t = 0; t < density; t++)
                {
                    if (index >= vectors.Count) 
                        return;

                    float theta = (t / (float)(density - 1)) * Mathf.PI * 2f;

                    float x = R * Mathf.Cos(theta);
                    float z = R * Mathf.Sin(theta);

                    vectors[index].transform.localPosition = new Vector3(x, 0f, z);
                    index++;
                }
            }
        }
        else
        {
            for (int r = 0; r < nbCircles; r++)
            {
                float R = radius * (r / (float)(Mathf.Max(1, nbCircles - 1)));

                for (int t = 0; t < density; t++)
                {
                    float theta = Mathf.PI * (t / (float)(density - 1));

                    for (int p = 0; p < density; p++)
                    {
                        if (index >= vectors.Count) 
                            return;

                        float phi = 2f * Mathf.PI * (p / (float)(density - 1));

                        float x = R * Mathf.Sin(theta) * Mathf.Cos(phi);
                        float y = R * Mathf.Cos(theta);
                        float z = R * Mathf.Sin(theta) * Mathf.Sin(phi);

                        vectors[index].transform.localPosition = new Vector3(x, y, z);
                        index++;
                    }
                }
            }
        }
    }

    private void UpdateCubicArrowPositions()
    {
        float step = (density > 1) ? vectorOffset / (density - 1) : 0f;
        int index = 0;

        if (!field3D)
        {
            for (int i = 0; i < density; i++)
            {
                for (int k = 0; k < density; k++)
                {
                    if (index >= vectors.Count)
                        return;

                    vectors[index].transform.localPosition = new(-vectorOffset / 2f + i * step,
                                                                  0f,
                                                                  -vectorOffset / 2f + k * step);
                    index++;
                }
            }
        }
        else
        {
            for (int i = 0; i < density; i++)
            {
                for (int j = 0; j < density; j++)
                {
                    for (int k = 0; k < density; k++)
                    {
                        if (index >= vectors.Count)
                            return;

                        vectors[index].transform.localPosition = new(-vectorOffset / 2f + i * step,
                                                                      -vectorOffset / 2f + j * step,
                                                                      -vectorOffset / 2f + k * step);
                        index++;
                    }
                }
            }
        }
    }

    private void UpdateArrowPositions()
    {
        if(circularField)
            UpdateCircularArrowPositions();
        else 
            UpdateCubicArrowPositions();
    }

    private void CreateArrow(Vector3 localPos)
    {
        GameObject arrow = pool.GetPooledObject();

        if (arrow == null)
            return;

        arrow.transform.SetParent(transform, false);
        arrow.transform.localPosition = localPos;
        arrow.SetActive(true);

        vectors.Add(arrow);
    }

    private void UpdateDirections()
    {
        if (verlet == null ) 
            return;

        foreach (GameObject arrow in vectors)
        {
            if (arrow == null) 
                continue;

            float distanceToCenter = Vector3.Distance(arrow.transform.position, transform.position);

            if (distanceToCenter - (arrow.GetComponent<CapsuleCollider>().height / 2 * arrow.transform.lossyScale.x) < transform.localScale.x)
            {
                arrow.SetActive(false);
                continue;
            }
            else if (displayField)
            {
                if (!arrow.activeSelf)
                    arrow.SetActive(true);
            }

            if (!arrow.activeSelf)
                continue;

            Vector3 direction = Vector3.zero;

            if (ignoreSun)
                direction = SolarSystemManager.instance.gravitationalField.ComputeGravitationalFieldAcceleration(arrow.transform.position, sun);
            else
                direction = SolarSystemManager.instance.gravitationalField.ComputeGravitationalFieldAcceleration(arrow.transform.position, null);

            if (direction != Vector3.zero)
            {
                arrow.transform.rotation = Quaternion.LookRotation(direction);
                arrow.transform.Rotate(0f, -90f, 0f);
            }
        }
    }

    private void HideField()
    {
        foreach (GameObject arrow in vectors)
        {
            if (arrow == null) 
                continue;

            arrow.SetActive(false);
            arrow.transform.SetParent(null, false);
        }
    }

    private void ShowField()
    {
        foreach (GameObject arrow in vectors)
        {
            if (arrow == null) 
                continue;

            arrow.transform.SetParent(transform, false);
            arrow.SetActive(true);
        }
    }

    public void DisplayField(bool display)
    {
        displayField = display;
    }

    public void IgnoreSun(bool ignore)
    {
        ignoreSun = ignore;
    }

    public void SetField3D(bool field)
    {
        field3D = field;
    }

    public void SetCircularField(bool circular)
    {
        circularField = circular;
    }

    public void UpdateDensity(int newDensity)
    {
        density = newDensity;
    }

    public void UpdateVectorOffset(float newVectorOffset)
    {
        vectorOffset = newVectorOffset;
    }

    public void UpdateNumberCircle(int newNumberCircle)
    {
        nbCircles = newNumberCircle;
    }

    private bool DataChanged()
    {
        return density != lastDensity || field3D != lastField3D || circularField != lastCircularField;
    }

    private bool OffsetChanged()
    {
        return Mathf.Abs(vectorOffset - lastOffset) > 0.001f;
    }

    private bool NbCirclesChanged()
    {
        return nbCircles != lastNbCircles;
    }

    private void SaveSettings()
    {
        lastDensity = density;
        lastOffset = vectorOffset;
        lastField3D = field3D;
        lastCircularField = circularField;
        lastNbCircles = nbCircles;
    }

    private void ClearField()
    {
        for (int i = vectors.Count - 1; i >= 0; i--)
        {
            if (vectors[i] == null) 
            { 
                vectors.RemoveAt(i); 
                continue; 
            }

            vectors[i].transform.SetParent(null, false);
            pool.ReEnqueue(vectors[i]);
            vectors.RemoveAt(i);
        }
        vectors.Clear();
    }
}