using System.Collections.Generic;
using UnityEngine;

public class VectorialField : MonoBehaviour
{
    private ObjectPool pool;

    public bool displayField = false;
    public bool field3D = false;

    [Range(2f, 10f)]
    public int density;
    public int size;

    private List<GameObject> vectors = new();
    private Verlet verlet;
    private GameObject sun;


    private int lastDensity;
    private int lastSize;
    private bool lastField3D;

    void Start()
    {
        verlet = GetComponent<Verlet>();
        pool = GetComponent<ObjectPool>();
        sun = GameObject.Find("Sun");

        GenerateField();
        SaveLastSettings();
    }

    void Update()
    {
        if (SettingsHaveChanged())
        {
            GenerateField();
            SaveLastSettings();
        }

        if (!displayField)
        {
            HideField();
            return;
        }

        ShowField();

        for (int i = 0; i < vectors.Count; i++)
        {
            if (vectors[i].activeSelf)
            {
                Vector3 direction =
               verlet.gravitationalField.ComputeGravitationalAcceleration(vectors[i].transform.position, sun);

                if (direction != Vector3.zero)
                {
                    vectors[i].transform.rotation = Quaternion.LookRotation(direction);
                    vectors[i].transform.Rotate(0f, -90f, 0f);
                }
            }
           
        }
    }

    private void GenerateField()
    {
        ClearField();

        float step = size / (density - 1);

        if (!field3D)
        {
            for (int i = 0; i < density; i++)
            {
                for (int j = 0; j < density; j++)
                {
                    Vector3 pos = new Vector3(
                        -size / 2 + i * step,
                        0,
                        -size / 2 + j * step
                    );

                    CreateArrow(pos);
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
                        Vector3 pos = new Vector3(
                            -size / 2 + i * step,
                            -size / 2 + j * step,
                            -size / 2 + k * step
                        );

                        CreateArrow(pos);
                    }
                }
            }
        }
    }

    private void CreateArrow(Vector3 localPos)
    {
        GameObject arrow = pool.GetPooledObject();
        arrow.SetActive(true);

        arrow.transform.localPosition = localPos;
        vectors.Add(arrow);

        arrow.transform.SetParent(transform);
    }

    private void ClearField()
    {
        foreach (GameObject obj in vectors)
        {
            obj.SetActive(false);
            pool.ReEnqueue(obj);
        }

        vectors.Clear();
    }

    private void HideField()
    {
        foreach (GameObject obj in vectors)
        {
            obj.SetActive(false);
        }
    }

    private void ShowField()
    {
        foreach (GameObject obj in vectors)
        {
            if (!obj.activeSelf)
                obj.SetActive(true);
        }
    }


    private bool SettingsHaveChanged()
    {
        return density != lastDensity ||
               size != lastSize ||
               field3D != lastField3D;
    }

    private void SaveLastSettings()
    {
        lastDensity = density;
        lastSize = size;
        lastField3D = field3D;
    }
}