using System.Collections.Generic;
using UnityEngine;

public class VectorialField : MonoBehaviour
{
    [SerializeField] private bool ignoreSun = true;
    [SerializeField] private bool displayField = true;
    [SerializeField] private bool field3D = false;

    [Range(2, 10)]
    [SerializeField] private int density = 7;
    [SerializeField] private float size = 4f;

    private List<GameObject> vectors = new();
    private Verlet verlet;
    private GameObject sun;

    private ObjectPool pool;
    private int lastDensity;
    private float lastSize;
    private bool lastField3D;

    void Start()
    {
        verlet = GetComponent<Verlet>();
        pool = SolarSystemManager.instance.vectorPool;
        sun = GameObject.Find("Sun");

        density = 7;
        size = 4;
        displayField = true;

        GenerateField();
        SaveSettings();
    }

    void Update()
    {
        if (DensityChanged())
        {
            GenerateField();
        }
        else if (SizeChanged())
        {
            UpdateArrowPositions();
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

    private void GenerateField()
    {
        ClearField();

        float step = (density > 1) ? size / (density - 1) : 0f;
        int created = 0;

        if (!field3D)
        {
            for (int i = 0; i < density; i++)
            {
                for (int k = 0; k < density; k++)
                {
                    Vector3 local = new(-size / 2f + i * step, 
                                        0f, 
                                        -size / 2f + k * step);
                    CreateArrow(local);
                    created++;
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
                        Vector3 local = new(-size / 2f + i * step, 
                                            -size / 2f + j * step, 
                                            -size / 2f + k * step);
                        CreateArrow(local);
                        created++;
                    }
                }
            }
        }
    }

    private void UpdateArrowPositions()
    {
        float step = (density > 1) ? size / (density - 1) : 0f;
        int index = 0;

        if (!field3D)
        {
            for (int i = 0; i < density; i++)
            {
                for (int k = 0; k < density; k++)
                {
                    if (index >= vectors.Count) 
                        return;

                    vectors[index].transform.localPosition = new (-size / 2f + i * step, 
                                                                  0f, 
                                                                  -size / 2f + k * step);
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

                        vectors[index].transform.localPosition = new (-size / 2f + i * step, 
                                                                      -size / 2f + j * step, 
                                                                      -size / 2f + k * step);
                        index++;
                    }
                }
            }
        }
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

    private bool DensityChanged()
    {
        return density != lastDensity || field3D != lastField3D;
    }

    private bool SizeChanged()
    {
        return Mathf.Abs(size - lastSize) > 0.001f;
    }

    private void SaveSettings()
    {
        lastDensity = density;
        lastSize = size;
        lastField3D = field3D;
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