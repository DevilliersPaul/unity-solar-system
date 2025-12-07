using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SolarSystemManager : MonoBehaviour
{
    public static SolarSystemManager instance;

    public float timeStep = 3600f;
    public float astronomicUnit = 1.495978707e11f;
    public float astronomicMass = 5.972e24f;
    public float astronomicVelocity = 1e+3f;

    public List<Verlet> astralObjects = new();

    private const double GConstant = 6.67430e-11;

    [HideInInspector] public GravitationalField gravitationalField;
    [HideInInspector] public ObjectPool vectorPool;
    [HideInInspector] public int initAstralObjectsCount;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        gravitationalField = GetComponent<GravitationalField>();
        vectorPool = GetComponent<ObjectPool>();
        initAstralObjectsCount = astralObjects.Count;
    }

    public double GetGravitationnalConst()
    {
        return GConstant;
    }
}