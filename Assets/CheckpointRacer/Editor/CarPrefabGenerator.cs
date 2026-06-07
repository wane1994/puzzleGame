using System.IO;
using CheckpointRacer;
using UnityEditor;
using UnityEngine;

public static class CarPrefabGenerator
{
    private const string PrefabFolder = "Assets/CheckpointRacer/Resources/Prefabs";
    private const string PrefabPath = PrefabFolder + "/Car.prefab";
    private const string ModelPath = "Assets/CheckpointRacer/Resources/Models/CarModel.obj";

    [InitializeOnLoadMethod]
    private static void CreatePrefabOnLoad()
    {
        if (!File.Exists(PrefabPath))
        {
            CreateCarPrefab();
        }
    }

    [MenuItem("Tools/Checkpoint Racer/Rebuild Car Prefab")]
    public static void CreateCarPrefab()
    {
        Directory.CreateDirectory(PrefabFolder);

        GameObject car = new GameObject("Car");
        var collider = car.AddComponent<BoxCollider>();
        collider.size = new Vector3(1.6f, 0.8f, 2.4f);

        var body = car.AddComponent<Rigidbody>();
        body.mass = 1.5f;
        body.linearDamping = 0.35f;
        body.angularDamping = 2.5f;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        car.AddComponent<RaceCarController>();

        GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if (modelAsset != null)
        {
            GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
            model.name = "Car Model";
            model.transform.SetParent(car.transform, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;
        }

        PrefabUtility.SaveAsPrefabAsset(car, PrefabPath);
        Object.DestroyImmediate(car);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
