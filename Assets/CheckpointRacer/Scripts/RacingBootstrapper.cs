using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CheckpointRacer
{
    public sealed class RacingBootstrapper : MonoBehaviour
    {
        private Material grassMaterial;
        private Material roadMaterial;
        private Material wallMaterial;
        private Material carMaterial;
        private Material carRoofMaterial;
        private Material wheelMaterial;
        private Material windowMaterial;
        private Material checkpointMaterial;
        private Material nextCheckpointMaterial;
        private Material finishMaterial;
        private Material hazardMaterial;
        private Material boostMaterial;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateGameIfNeeded()
        {
            if (SceneManager.GetActiveScene().name != "RaceMain")
            {
                return;
            }

            if (FindObjectOfType<RacingBootstrapper>() != null)
            {
                return;
            }

            new GameObject("Racing Bootstrapper").AddComponent<RacingBootstrapper>();
        }

        private void Awake()
        {
            BuildMaterials();
            BuildRace();
        }

        private void BuildMaterials()
        {
            grassMaterial = MakeMaterial("Grass", new Color(0.18f, 0.46f, 0.22f));
            roadMaterial = MakeMaterial("Road", new Color(0.14f, 0.15f, 0.16f));
            wallMaterial = MakeMaterial("Track Barriers", new Color(0.85f, 0.84f, 0.78f));
            carMaterial = MakeMaterial("Car", new Color(0.9f, 0.18f, 0.13f));
            carRoofMaterial = MakeMaterial("Car Roof", new Color(0.72f, 0.08f, 0.07f));
            wheelMaterial = MakeMaterial("Wheels", new Color(0.03f, 0.03f, 0.035f));
            windowMaterial = MakeTransparentMaterial("Windows", new Color(0.4f, 0.82f, 1f, 0.45f));
            checkpointMaterial = MakeTransparentMaterial("Checkpoint", new Color(1f, 0.76f, 0.18f, 0.25f));
            nextCheckpointMaterial = MakeTransparentMaterial("Next Checkpoint", new Color(0.16f, 0.75f, 1f, 0.35f));
            finishMaterial = MakeTransparentMaterial("Finish", new Color(0.25f, 1f, 0.55f, 0.42f));
            hazardMaterial = MakeMaterial("Hazard", new Color(0.8f, 0.08f, 0.08f));
            boostMaterial = MakeMaterial("Boost", new Color(0.16f, 0.72f, 1f));
        }

        private void BuildRace()
        {
            RaceHud hud = BuildHud();
            CreateGround();
            CreateTrack();
            CreateBarriers();

            GameObject car = CreateCar(new Vector3(-15f, 0.7f, -8f), Quaternion.Euler(0f, 90f, 0f), hud);
            CheckpointManager manager = CreateCheckpointManager(hud);

            CreateCheckpoint(manager, 0, new Vector3(-5f, 0.8f, -8f), new Vector3(1f, 1.6f, 5f));
            CreateCheckpoint(manager, 1, new Vector3(12f, 0.8f, -2f), new Vector3(5f, 1.6f, 1f));
            CreateCheckpoint(manager, 2, new Vector3(5f, 0.8f, 9f), new Vector3(1f, 1.6f, 5f));
            CreateCheckpoint(manager, 3, new Vector3(-13f, 0.8f, 4f), new Vector3(5f, 1.6f, 1f));
            CreateFinish(manager, new Vector3(-15f, 0.8f, -8f), new Vector3(5f, 1.6f, 1f));

            manager.StartRace();

            CreateHazard(new Vector3(1f, 0.06f, -2f), new Vector3(4f, 0.12f, 2f), car.GetComponent<RaceCarController>());
            CreateBoostPad(new Vector3(8f, 0.07f, 6f), new Vector3(4f, 0.14f, 1.6f));
            CreateLighting();
            CreateCamera(car.transform);
        }

        private RaceHud BuildHud()
        {
            var canvasObject = new GameObject("Race HUD");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();

            Text statusText = CreateText(canvasObject.transform, "Status Text", new Vector2(20f, -20f), TextAnchor.UpperLeft, 20);
            Text finishText = CreateText(canvasObject.transform, "Finish Text", Vector2.zero, TextAnchor.MiddleCenter, 42);
            finishText.gameObject.SetActive(false);

            var hud = canvasObject.AddComponent<RaceHud>();
            hud.statusText = statusText;
            hud.finishText = finishText;
            return hud;
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchoredPosition, TextAnchor anchor, int fontSize)
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);

            var rectTransform = textObject.AddComponent<RectTransform>();
            bool centered = anchor == TextAnchor.MiddleCenter;
            rectTransform.anchorMin = centered ? new Vector2(0.5f, 0.5f) : new Vector2(0f, 1f);
            rectTransform.anchorMax = rectTransform.anchorMin;
            rectTransform.pivot = centered ? new Vector2(0.5f, 0.5f) : new Vector2(0f, 1f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = centered ? new Vector2(760f, 140f) : new Vector2(780f, 100f);

            var text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = anchor;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Grass Field";
            ground.transform.position = new Vector3(0f, -0.08f, 0f);
            ground.transform.localScale = new Vector3(42f, 0.16f, 30f);
            ground.GetComponent<Renderer>().material = grassMaterial;
        }

        private void CreateTrack()
        {
            CreateRoad(new Vector3(0f, 0f, -8f), new Vector3(32f, 0.12f, 5f));
            CreateRoad(new Vector3(14f, 0f, 0f), new Vector3(5f, 0.12f, 21f));
            CreateRoad(new Vector3(0f, 0f, 9f), new Vector3(32f, 0.12f, 5f));
            CreateRoad(new Vector3(-16f, 0f, 0f), new Vector3(5f, 0.12f, 21f));
            CreateRoad(new Vector3(4f, 0.01f, 1f), new Vector3(9f, 0.13f, 4f));
        }

        private void CreateRoad(Vector3 position, Vector3 scale)
        {
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Road";
            road.transform.position = position;
            road.transform.localScale = scale;
            road.GetComponent<Renderer>().material = roadMaterial;
        }

        private void CreateBarriers()
        {
            CreateBarrier(new Vector3(0f, 0.55f, -11f), new Vector3(34f, 1.1f, 0.5f));
            CreateBarrier(new Vector3(0f, 0.55f, -5f), new Vector3(25f, 1.1f, 0.5f));
            CreateBarrier(new Vector3(17f, 0.55f, 0f), new Vector3(0.5f, 1.1f, 23f));
            CreateBarrier(new Vector3(11f, 0.55f, 0f), new Vector3(0.5f, 1.1f, 13f));
            CreateBarrier(new Vector3(0f, 0.55f, 12f), new Vector3(34f, 1.1f, 0.5f));
            CreateBarrier(new Vector3(0f, 0.55f, 6f), new Vector3(25f, 1.1f, 0.5f));
            CreateBarrier(new Vector3(-19f, 0.55f, 0f), new Vector3(0.5f, 1.1f, 23f));
            CreateBarrier(new Vector3(-13f, 0.55f, 0f), new Vector3(0.5f, 1.1f, 13f));
        }

        private void CreateBarrier(Vector3 position, Vector3 scale)
        {
            GameObject barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barrier.name = "Barrier";
            barrier.transform.position = position;
            barrier.transform.localScale = scale;
            barrier.GetComponent<Renderer>().material = wallMaterial;
        }

        private GameObject CreateCar(Vector3 position, Quaternion rotation, RaceHud hud)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/Car");
            GameObject car = prefab != null ? Instantiate(prefab) : new GameObject("Player Car");
            car.name = "Player Car";
            car.transform.position = position;
            car.transform.rotation = rotation;

            var collider = car.GetComponent<BoxCollider>();
            if (collider == null)
            {
                collider = car.AddComponent<BoxCollider>();
                collider.size = new Vector3(1.6f, 0.8f, 2.4f);
            }

            var body = car.GetComponent<Rigidbody>();
            if (body == null)
            {
                body = car.AddComponent<Rigidbody>();
            }
            body.mass = 1.5f;
            body.linearDamping = 0.35f;
            body.angularDamping = 2.5f;
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            var controller = car.GetComponent<RaceCarController>();
            if (controller == null)
            {
                controller = car.AddComponent<RaceCarController>();
            }
            controller.spawnPoint = position;
            controller.spawnRotation = rotation;
            controller.hud = hud;

            if (prefab == null)
            {
                CreateCarModel(car.transform);
            }

            return car;
        }

        private void CreateCarModel(Transform car)
        {
            GameObject modelAsset = Resources.Load<GameObject>("Models/CarModel");
            if (modelAsset != null)
            {
                GameObject model = Instantiate(modelAsset, car);
                model.name = "Car Model";
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = Vector3.one;
                return;
            }

            CreateVisualCube(car, "Car Body", new Vector3(0f, 0f, 0f), new Vector3(1.55f, 0.55f, 2.35f), carMaterial);
            CreateVisualCube(car, "Car Cabin", new Vector3(0f, 0.45f, -0.15f), new Vector3(1.05f, 0.55f, 1.05f), carRoofMaterial);
            CreateVisualCube(car, "Front Window", new Vector3(0f, 0.49f, 0.5f), new Vector3(0.9f, 0.32f, 0.08f), windowMaterial);
            CreateVisualCube(car, "Rear Window", new Vector3(0f, 0.49f, -0.72f), new Vector3(0.9f, 0.32f, 0.08f), windowMaterial);
            CreateVisualCube(car, "Front Lights", new Vector3(0f, 0.05f, 1.2f), new Vector3(1.05f, 0.14f, 0.08f), MakeMaterial("Headlights", new Color(1f, 0.88f, 0.25f)));

            CreateWheel(car, new Vector3(-0.86f, -0.28f, 0.72f));
            CreateWheel(car, new Vector3(0.86f, -0.28f, 0.72f));
            CreateWheel(car, new Vector3(-0.86f, -0.28f, -0.72f));
            CreateWheel(car, new Vector3(0.86f, -0.28f, -0.72f));
        }

        private void CreateVisualCube(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            part.GetComponent<Renderer>().material = material;
            Destroy(part.GetComponent<Collider>());
        }

        private void CreateWheel(Transform parent, Vector3 localPosition)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Wheel";
            wheel.transform.SetParent(parent, false);
            wheel.transform.localPosition = localPosition;
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.32f, 0.16f, 0.32f);
            wheel.GetComponent<Renderer>().material = wheelMaterial;
            Destroy(wheel.GetComponent<Collider>());
        }

        private CheckpointManager CreateCheckpointManager(RaceHud hud)
        {
            var managerObject = new GameObject("Checkpoint Manager");
            var manager = managerObject.AddComponent<CheckpointManager>();
            manager.hud = hud;
            return manager;
        }

        private void CreateCheckpoint(CheckpointManager manager, int index, Vector3 position, Vector3 scale)
        {
            GameObject checkpoint = GameObject.CreatePrimitive(PrimitiveType.Cube);
            checkpoint.name = $"Checkpoint {index + 1}";
            checkpoint.transform.position = position;
            checkpoint.transform.localScale = scale;
            checkpoint.GetComponent<Renderer>().material = checkpointMaterial;
            checkpoint.GetComponent<Collider>().isTrigger = true;

            var marker = checkpoint.AddComponent<RaceCheckpoint>();
            marker.index = index;
            marker.manager = manager;
            marker.normalMaterial = checkpointMaterial;
            marker.nextMaterial = nextCheckpointMaterial;
            manager.RegisterCheckpoint(marker);
        }

        private void CreateFinish(CheckpointManager manager, Vector3 position, Vector3 scale)
        {
            GameObject finish = GameObject.CreatePrimitive(PrimitiveType.Cube);
            finish.name = "Finish";
            finish.transform.position = position;
            finish.transform.localScale = scale;
            finish.GetComponent<Renderer>().material = finishMaterial;
            finish.GetComponent<Collider>().isTrigger = true;

            var finishZone = finish.AddComponent<FinishZone>();
            finishZone.manager = manager;
        }

        private void CreateHazard(Vector3 position, Vector3 scale, RaceCarController car)
        {
            GameObject hazard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hazard.name = "Reset Zone";
            hazard.transform.position = position;
            hazard.transform.localScale = scale;
            hazard.GetComponent<Renderer>().material = hazardMaterial;
            hazard.GetComponent<Collider>().isTrigger = true;

            var resetZone = hazard.AddComponent<ResetZone>();
            resetZone.car = car;
        }

        private void CreateBoostPad(Vector3 position, Vector3 scale)
        {
            GameObject boost = GameObject.CreatePrimitive(PrimitiveType.Cube);
            boost.name = "Boost Pad";
            boost.transform.position = position;
            boost.transform.localScale = scale;
            boost.GetComponent<Renderer>().material = boostMaterial;
            boost.GetComponent<Collider>().isTrigger = true;
            boost.AddComponent<BoostPad>();
        }

        private void CreateLighting()
        {
            var lightObject = new GameObject("Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.3f;
            lightObject.transform.rotation = Quaternion.Euler(52f, -30f, 0f);
        }

        private void CreateCamera(Transform target)
        {
            var cameraObject = new GameObject("Race Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 62f;
            cameraObject.AddComponent<AudioListener>();

            var follow = cameraObject.AddComponent<RaceCameraFollow>();
            follow.target = target;
        }

        private static Material MakeMaterial(string name, Color color)
        {
            var material = new Material(Shader.Find("Standard"));
            material.name = name;
            material.color = color;
            return material;
        }

        private static Material MakeTransparentMaterial(string name, Color color)
        {
            var material = MakeMaterial(name, color);
            material.SetFloat("_Mode", 3f);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.DisableKeyword("_ALPHATEST_ON");
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = 3000;
            return material;
        }
    }
}
