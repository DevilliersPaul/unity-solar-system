using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class VectorialField : MonoBehaviour
{
    [SerializeField] private GameObject vectorPrefab;

    [HideInInspector] public bool displayField = false;

    private List<GameObject> vectors = new();

    public float density = 1f;
    private Verlet verlet;
    private GameObject sun;

    void Start()
    {
        verlet = GetComponent<Verlet>();
        displayField = true;

        for(int i = 0; i < 10; i++)
        {
            for(int j = 0; j < 10; j++)
            {
                Vector3 position = new Vector3(i * density, transform.position.y, j * density);
                vectors.Add(Instantiate(vectorPrefab, position, Quaternion.identity, transform));
                vectors[i * 10 + j].transform.SetParent(transform);
            }
        }

        sun = GameObject.Find("Sun");
    }

    // Update is called once per frame
    void Update()
    {
        if (!displayField)
            return;

        for(int i = 0; i < vectors.Count; i++)
        {
            Vector3 direction = verlet.gravitationalField.ComputeGravitationalAcceleration(vectors[i].transform.position, sun);
            vectors[i].transform.rotation = Quaternion.LookRotation(direction);
            vectors[i].transform.Rotate(0f, -90f, 0f);
        }
    }
}
