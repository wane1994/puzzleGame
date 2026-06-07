using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

namespace CubesAndButtons
{
    public sealed class PuzzleBootstrapper : MonoBehaviour
    {
        private Material floorMaterial;
        private Material wallMaterial;
        private Material playerMaterial;
        private Material cubeMaterial;
        private Material buttonMaterial;
        private Material activeButtonMaterial;
        private Material doorMaterial;
        private Material goalMaterial;

        private GameObject worldRoot;
        private static PuzzleBootstrapper instance;
        public static PuzzleBootstrapper Instance => instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateGameIfNeeded()
        {
            if (SceneManager.GetActiveScene().name != "Main")
            {
                return;
            }

            if (FindObjectOfType<PuzzleBootstrapper>() != null)
            {
                return;
            }

            new GameObject("Puzzle Bootstrapper").AddComponent<PuzzleBootstrapper>();
        }

        private void Awake()
        {
            instance = this;
            BuildMaterials();
            BuildWorld();
        }

        private void BuildMaterials()
        {
            floorMaterial = MakeMaterial("Floor", new Color(0.62f, 0.66f, 0.62f));
            wallMaterial = MakeMaterial("Walls", new Color(0.28f, 0.31f, 0.34f));
            playerMaterial = MakeMaterial("Player", new Color(0.15f, 0.42f, 0.88f));
            cubeMaterial = MakeMaterial("Pushable Cubes", new Color(0.91f, 0.58f, 0.2f));
            buttonMaterial = MakeMaterial("Buttons", new Color(0.45f, 0.11f, 0.1f));
            activeButtonMaterial = MakeMaterial("Active Buttons", new Color(0.18f, 0.72f, 0.32f));
            doorMaterial = MakeMaterial("Door", new Color(0.18f, 0.46f, 0.7f));
            goalMaterial = MakeMaterial("Goal", new Color(0.32f, 0.85f, 0.8f, 0.55f));
        }

        private void CreateWorldRoot()
        {
            if (worldRoot != null)
            {
                return;
            }

            worldRoot = new GameObject("Puzzle World");
        }

        public void StartTransitionToLevel2()
        {
            StartCoroutine(TransitionToLevel2());
        }

        public IEnumerator TransitionToLevel2()
        {
            yield return new WaitForSeconds(1.5f);
            LoadLevel2InPlace();
        }

        public void LoadLevel2InPlace()
        {
            ResetWorld();
            BuildWorld2();
        }

        private void ResetWorld()
        {
            if (worldRoot == null)
            {
                return;
            }

            Destroy(worldRoot);
            worldRoot = null;
        }

        private void BuildWorld()
        {
            CreateWorldRoot();
            var hud = BuildHud();

            CreateFloor();
            CreateWalls();
            CreateObstacle(new Vector3(0f, 0.5f, 3f), new Vector3(8f, 1f, 1f));
            CreateObstacle(new Vector3(-3f, 0.5f, -2f), new Vector3(1f, 1f, 6f));
            CreateObstacle(new Vector3(4f, 0.5f, -1f), new Vector3(1f, 1f, 5f));

            GameObject player = CreatePlayer(new Vector3(-7f, 0.8f, -5f), hud);
            GameObject door = CreateDoor(new Vector3(0f, 1.5f, 3f));

            ButtonPlate firstButton = CreateButton(new Vector3(-5f, 0.08f, 4.8f), door);
            ButtonPlate secondButton = CreateButton(new Vector3(6f, 0.08f, -3.8f), door);
            Door puzzleDoor = door.GetComponent<Door>();
            puzzleDoor.requiredButtons = 2;

            CreatePushableCube(new Vector3(-6f, 0.6f, 1f), 4);
            CreatePushableCube(new Vector3(3f, 0.6f, -4f), 4);

            firstButton.SetHud(hud);
            secondButton.SetHud(hud);

            CreateGoal(new Vector3(7f, 0.1f, 5f), hud);
            CreateLighting();
            CreateCamera(player.transform);
        }
        public void BuildWorld2()
        {
            CreateWorldRoot();
            
            var hud = BuildHud();

            CreateFloor();
            CreateWalls();
            CreateObstacle(new Vector3(5.92f, 0.5f, 3f),new Vector3(8f,1f,1f));
            CreateObstacle(new Vector3(4f, 0.5f, 0.62f),new Vector3(1f,1f,5f));
            CreateObstacle(new Vector3(-3f, 0.5f, 3f),new Vector3(1,1,7));

            GameObject player = CreatePlayer(new Vector3(-7f, 0.8f, -5f), hud);
            GameObject door = CreateDoor(new Vector3(0f, 1.5f, 3f));

            ButtonPlate firstButton = CreateButton(new Vector3(-5f, 0.08f, 4.8f), door);
            ButtonPlate secondButton = CreateButton(new Vector3(6f, 0.08f, -3.8f), door);
            Door puzzleDoor = door.GetComponent<Door>();
            puzzleDoor.requiredButtons = 2;

            CreatePushableCube(new Vector3(-6f, 0.6f, 1f), 10);
            CreatePushableCube(new Vector3(3f, 0.6f, -4f), 10);

            firstButton.SetHud(hud);
            secondButton.SetHud(hud);

            CreateGoal(new Vector3(7f, 0.1f, 5f), hud);
            CreateLighting();
            CreateCamera(player.transform);
        }

        private HudController BuildHud()
        {
            var canvasObject = new GameObject("HUD");
            canvasObject.transform.SetParent(worldRoot.transform, false);
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();

            Text text = CreateText(canvasObject.transform, "Objective Text", new Vector2(20f, -20f), TextAnchor.UpperLeft, 20);
            Text winText = CreateText(canvasObject.transform, "Win Text", Vector2.zero, TextAnchor.MiddleCenter, 42);
            winText.gameObject.SetActive(false);

            var hud = canvasObject.AddComponent<HudController>();
            hud.objectiveText = text;
            hud.winText = winText;
            hud.SetButtonsPressed(0, 2);
            return hud;
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchoredPosition, TextAnchor anchor, int fontSize)
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);

            var rectTransform = textObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = anchor == TextAnchor.MiddleCenter ? new Vector2(0.5f, 0.5f) : new Vector2(0f, 1f);
            rectTransform.anchorMax = rectTransform.anchorMin;
            rectTransform.pivot = anchor == TextAnchor.MiddleCenter ? new Vector2(0.5f, 0.5f) : new Vector2(0f, 1f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = anchor == TextAnchor.MiddleCenter ? new Vector2(760f, 120f) : new Vector2(760f, 80f);

            var text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = anchor;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private void CreateFloor()
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.SetParent(worldRoot.transform, false);
            floor.transform.position = new Vector3(0f, -0.05f, 0f);
            floor.transform.localScale = new Vector3(18f, 0.1f, 14f);
            floor.GetComponent<Renderer>().material = floorMaterial;
        }

        private void CreateWalls()
        {
            CreateObstacle(new Vector3(0f, 0.75f, 7f), new Vector3(18f, 1.5f, 0.5f));
            CreateObstacle(new Vector3(0f, 0.75f, -7f), new Vector3(18f, 1.5f, 0.5f));
            CreateObstacle(new Vector3(-9f, 0.75f, 0f), new Vector3(0.5f, 1.5f, 14f));
            CreateObstacle(new Vector3(9f, 0.75f, 0f), new Vector3(0.5f, 1.5f, 14f));
        }

        private void CreateObstacle(Vector3 position, Vector3 scale)
        {
            GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obstacle.name = "Wall";
            obstacle.transform.SetParent(worldRoot.transform, false);
            obstacle.transform.position = position;
            obstacle.transform.localScale = scale;
            obstacle.GetComponent<Renderer>().material = wallMaterial;
        }

        private GameObject CreatePlayer(Vector3 position, HudController hud)
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.SetParent(worldRoot.transform, false);
            player.transform.position = position;
            player.GetComponent<Renderer>().material = playerMaterial;

            var body = player.AddComponent<Rigidbody>();
            body.mass = 2f;
            body.constraints = RigidbodyConstraints.FreezeRotation;

            var controller = player.AddComponent<PlayerController>();
            controller.hud = hud;
            controller.spawnPoint = position;
            return player;
        }

        private void CreatePushableCube(Vector3 position, int Mass)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Pushable Cube";
            cube.transform.SetParent(worldRoot.transform, false);
            cube.transform.position = position;
            cube.transform.localScale = Vector3.one * 1.1f;
            cube.GetComponent<Renderer>().material = cubeMaterial;

            var body = cube.AddComponent<Rigidbody>();
            body.mass = Mass;
            body.linearDamping = 0.8f;
            body.angularDamping = 1.4f;
            cube.AddComponent<PushableCube>();
        }

        private ButtonPlate CreateButton(Vector3 position, GameObject door)
        {
            GameObject button = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            button.name = "Pressure Button";
            button.transform.SetParent(worldRoot.transform, false);
            button.transform.position = position;
            button.transform.localScale = new Vector3(1.2f, 0.08f, 1.2f);
            button.GetComponent<Renderer>().material = buttonMaterial;

            Collider collider = button.GetComponent<Collider>();
            collider.isTrigger = true;

            var plate = button.AddComponent<ButtonPlate>();
            plate.normalMaterial = buttonMaterial;
            plate.activeMaterial = activeButtonMaterial;
            plate.linkedDoor = door.GetComponent<Door>();
            return plate;
        }

        private GameObject CreateDoor(Vector3 position)
        {
            GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "Exit Door";
            door.transform.SetParent(worldRoot.transform, false);
            door.transform.position = position;
            door.transform.localScale = new Vector3(4f, 3f, 0.45f);
            door.GetComponent<Renderer>().material = doorMaterial;

            var doorScript = door.AddComponent<Door>();
            doorScript.closedPosition = position;
            doorScript.openPosition = position + Vector3.down * 3.2f;
            return door;
        }

        private void CreateGoal(Vector3 position, HudController hud)
        {
            GameObject goal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            goal.name = "Goal Zone";
            goal.transform.SetParent(worldRoot.transform, false);
            goal.transform.position = position;
            goal.transform.localScale = new Vector3(1.6f, 0.1f, 1.6f);
            goal.GetComponent<Renderer>().material = goalMaterial;
            goal.GetComponent<Collider>().isTrigger = true;

            var goalZone = goal.AddComponent<GoalZone>();
            goalZone.hud = hud;
        }

        private void CreateLighting()
        {
            var lightObject = new GameObject("Sun");
            lightObject.transform.SetParent(worldRoot.transform, false);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
        }

        private void CreateCamera(Transform target)
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.transform.SetParent(worldRoot.transform, false);
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 58f;
            cameraObject.AddComponent<AudioListener>();

            var follow = cameraObject.AddComponent<CameraFollow>();
            follow.target = target;
            follow.offset = new Vector3(0f, 9f, -8f);
        }

        private static Material MakeMaterial(string name, Color color)
        {
            var material = new Material(Shader.Find("Standard"));
            material.name = name;
            material.color = color;
            return material;
        }
    }
}
