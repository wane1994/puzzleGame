using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TreasureIslandEscape
{
    public sealed class TreasureIslandBootstrapper : MonoBehaviour
    {
        private Material waterMaterial;
        private Material beachMaterial;
        private Material jungleMaterial;
        private Material mazeMaterial;
        private Material centerMaterial;
        private Material treeMaterial;
        private Material trunkMaterial;
        private Material rockMaterial;
        private Material foodMaterial;
        private Material monsterMaterial;
        private Material treasureMaterial;
        private Material boatMaterial;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateGameIfNeeded()
        {
            if (SceneManager.GetActiveScene().name != "MainScene")
            {
                return;
            }

            if (FindObjectOfType<TreasureIslandBootstrapper>() != null)
            {
                return;
            }

            new GameObject("Treasure Island Bootstrapper").AddComponent<TreasureIslandBootstrapper>();
        }

        private void Awake()
        {
            BuildMaterials();
            BuildIsland();
        }

        private void BuildMaterials()
        {
            waterMaterial = MakeTransparentMaterial("Ocean Water", new Color(0.05f, 0.42f, 0.74f, 0.72f));
            beachMaterial = MakeMaterial("Beach Sand", new Color(0.82f, 0.69f, 0.42f));
            jungleMaterial = MakeMaterial("Jungle Ground", new Color(0.17f, 0.43f, 0.18f));
            mazeMaterial = MakeMaterial("Maze Ground", new Color(0.25f, 0.34f, 0.22f));
            centerMaterial = MakeMaterial("Ancient Center", new Color(0.44f, 0.39f, 0.3f));
            treeMaterial = MakeMaterial("Palm Leaves", new Color(0.09f, 0.45f, 0.14f));
            trunkMaterial = MakeMaterial("Palm Trunk", new Color(0.42f, 0.23f, 0.09f));
            rockMaterial = MakeMaterial("Rocks", new Color(0.36f, 0.36f, 0.34f));
            foodMaterial = MakeMaterial("Food", new Color(0.95f, 0.34f, 0.16f));
            monsterMaterial = MakeMaterial("Monster", new Color(0.34f, 0.08f, 0.38f));
            treasureMaterial = MakeMaterial("Treasure Gold", new Color(1f, 0.76f, 0.12f));
            boatMaterial = MakeMaterial("Boat Wood", new Color(0.45f, 0.22f, 0.08f));
        }

        private void BuildIsland()
        {
            TreasureHud hud = BuildHud();
            CreateOcean();
            CreateIslandZones();
            CreateDecorations();
            CreateMaze();

            GameObject player = CreatePlayer(new Vector3(-16f, 0.8f, -8f), hud);
            TreasureGameManager manager = CreateManager(hud, player.GetComponent<IslandPlayerController>());

            CreateBoat(new Vector3(-20f, 0.3f, -10f), manager);
            CreateFood(new Vector3(-10f, 0.45f, -3f), manager);
            CreateFood(new Vector3(6f, 0.45f, -8f), manager);
            CreateFood(new Vector3(12f, 0.45f, 6f), manager);
            CreateFood(new Vector3(-6f, 0.45f, 11f), manager);

            CreateMonster(new Vector3(13f, 0.9f, -2f), player.transform, manager);
            CreateMonster(new Vector3(-13f, 0.9f, 8f), player.transform, manager);

            CreateTreasure(new Vector3(0f, 0.5f, 0f), manager);
            CreateLighting();
            CreateCamera(player.transform);

            hud.ShowHint("Find the treasure. Eat food before hunger reaches zero.");
        }

        private TreasureHud BuildHud()
        {
            var canvasObject = new GameObject("Treasure HUD");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();

            Text statusText = CreateText(canvasObject.transform, "Status Text", new Vector2(20f, -20f), TextAnchor.UpperLeft, 20);
            Text messageText = CreateText(canvasObject.transform, "Message Text", Vector2.zero, TextAnchor.MiddleCenter, 42);
            messageText.gameObject.SetActive(false);

            var hud = canvasObject.AddComponent<TreasureHud>();
            hud.statusText = statusText;
            hud.messageText = messageText;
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
            rectTransform.sizeDelta = centered ? new Vector2(820f, 180f) : new Vector2(900f, 130f);

            var text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = anchor;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private void CreateOcean()
        {
            GameObject ocean = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ocean.name = "Ocean";
            ocean.transform.position = new Vector3(0f, -0.16f, 0f);
            ocean.transform.localScale = new Vector3(70f, 0.12f, 70f);
            ocean.GetComponent<Renderer>().material = waterMaterial;
        }

        private void CreateIslandZones()
        {
            CreateZone("Beach", Vector3.zero, new Vector3(42f, 0.18f, 30f), beachMaterial);
            CreateZone("Jungle", new Vector3(0f, 0.05f, 0f), new Vector3(31f, 0.18f, 21f), jungleMaterial);
            CreateZone("Maze Zone", new Vector3(0f, 0.1f, 1f), new Vector3(18f, 0.18f, 15f), mazeMaterial);
            CreateZone("Center", new Vector3(0f, 0.16f, 0f), new Vector3(5f, 0.18f, 5f), centerMaterial);
        }

        private void CreateZone(string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
            zone.name = name;
            zone.transform.position = position;
            zone.transform.localScale = scale;
            zone.GetComponent<Renderer>().material = material;
        }

        private void CreateDecorations()
        {
            Vector3[] treePositions =
            {
                new Vector3(-15f, 0f, 6f), new Vector3(-12f, 0f, 11f), new Vector3(-3f, 0f, 12f),
                new Vector3(8f, 0f, 11f), new Vector3(14f, 0f, 4f), new Vector3(13f, 0f, -9f),
                new Vector3(2f, 0f, -11f), new Vector3(-12f, 0f, -6f)
            };

            foreach (Vector3 position in treePositions)
            {
                CreatePalm(position);
            }

            CreateRock(new Vector3(17f, 0.4f, -2f), new Vector3(2f, 0.8f, 1.6f));
            CreateRock(new Vector3(-17f, 0.4f, 3f), new Vector3(2.2f, 0.9f, 1.8f));
            CreateRock(new Vector3(4f, 0.4f, 14f), new Vector3(2f, 0.8f, 1.2f));
        }

        private void CreatePalm(Vector3 position)
        {
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Palm Trunk";
            trunk.transform.position = position + new Vector3(0f, 1f, 0f);
            trunk.transform.localScale = new Vector3(0.25f, 1f, 0.25f);
            trunk.GetComponent<Renderer>().material = trunkMaterial;

            GameObject leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves.name = "Palm Leaves";
            leaves.transform.position = position + new Vector3(0f, 2.1f, 0f);
            leaves.transform.localScale = new Vector3(1.8f, 0.5f, 1.8f);
            leaves.GetComponent<Renderer>().material = treeMaterial;
            Destroy(leaves.GetComponent<Collider>());
        }

        private void CreateRock(Vector3 position, Vector3 scale)
        {
            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rock.name = "Rock";
            rock.transform.position = position;
            rock.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 45f), 0f);
            rock.transform.localScale = scale;
            rock.GetComponent<Renderer>().material = rockMaterial;
        }

        private void CreateMaze()
        {
            CreateMazeWall(new Vector3(-5.5f, 0.75f, 7f), new Vector3(7f, 1.5f, 0.6f));
            CreateMazeWall(new Vector3(5.5f, 0.75f, 7f), new Vector3(7f, 1.5f, 0.6f));
            CreateMazeWall(new Vector3(-5.5f, 0.75f, -7f), new Vector3(7f, 1.5f, 0.6f));
            CreateMazeWall(new Vector3(5.5f, 0.75f, -7f), new Vector3(7f, 1.5f, 0.6f));
            CreateMazeWall(new Vector3(-9f, 0.75f, -3.8f), new Vector3(0.6f, 1.5f, 6.4f));
            CreateMazeWall(new Vector3(-9f, 0.75f, 4.6f), new Vector3(0.6f, 1.5f, 4.8f));
            CreateMazeWall(new Vector3(9f, 0.75f, -4.6f), new Vector3(0.6f, 1.5f, 4.8f));
            CreateMazeWall(new Vector3(9f, 0.75f, 3.8f), new Vector3(0.6f, 1.5f, 6.4f));
            CreateMazeWall(new Vector3(-4f, 0.75f, 3f), new Vector3(8f, 1.5f, 0.6f));
            CreateMazeWall(new Vector3(5f, 0.75f, -2f), new Vector3(0.6f, 1.5f, 8f));
            CreateMazeWall(new Vector3(-3f, 0.75f, -3f), new Vector3(0.6f, 1.5f, 7f));
            CreateMazeWall(new Vector3(3f, 0.75f, 3f), new Vector3(6f, 1.5f, 0.6f));
        }

        private void CreateMazeWall(Vector3 position, Vector3 scale)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Maze Wall";
            wall.transform.position = position;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().material = rockMaterial;
        }

        private GameObject CreatePlayer(Vector3 position, TreasureHud hud)
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = position;
            player.GetComponent<Renderer>().material = MakeMaterial("Player Blue", new Color(0.16f, 0.45f, 0.95f));

            var body = player.AddComponent<Rigidbody>();
            body.mass = 2f;
            body.constraints = RigidbodyConstraints.FreezeRotation;

            var controller = player.AddComponent<IslandPlayerController>();
            controller.spawnPoint = position;
            controller.hud = hud;
            return player;
        }

        private TreasureGameManager CreateManager(TreasureHud hud, IslandPlayerController player)
        {
            var managerObject = new GameObject("Treasure Game Manager");
            var manager = managerObject.AddComponent<TreasureGameManager>();
            manager.hud = hud;
            manager.player = player;
            player.manager = manager;
            return manager;
        }

        private void CreateBoat(Vector3 position, TreasureGameManager manager)
        {
            GameObject boat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            boat.name = "Escape Boat";
            boat.transform.position = position;
            boat.transform.localScale = new Vector3(3f, 0.5f, 1.5f);
            boat.GetComponent<Renderer>().material = boatMaterial;
            boat.GetComponent<Collider>().isTrigger = true;

            var escapeBoat = boat.AddComponent<EscapeBoat>();
            escapeBoat.manager = manager;
        }

        private void CreateFood(Vector3 position, TreasureGameManager manager)
        {
            GameObject food = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            food.name = "Food";
            food.transform.position = position;
            food.transform.localScale = Vector3.one * 0.65f;
            food.GetComponent<Renderer>().material = foodMaterial;
            food.GetComponent<Collider>().isTrigger = true;

            var pickup = food.AddComponent<FoodPickup>();
            pickup.manager = manager;
        }

        private void CreateMonster(Vector3 position, Transform player, TreasureGameManager manager)
        {
            GameObject monster = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            monster.name = "Monster";
            monster.transform.position = position;
            monster.GetComponent<Renderer>().material = monsterMaterial;

            var body = monster.AddComponent<Rigidbody>();
            body.constraints = RigidbodyConstraints.FreezeRotation;
            body.mass = 2f;

            var controller = monster.AddComponent<MonsterController>();
            controller.player = player;
            controller.manager = manager;
        }

        private void CreateTreasure(Vector3 position, TreasureGameManager manager)
        {
            GameObject treasure = GameObject.CreatePrimitive(PrimitiveType.Cube);
            treasure.name = "Treasure Chest";
            treasure.transform.position = position;
            treasure.transform.localScale = new Vector3(1.5f, 0.8f, 1f);
            treasure.GetComponent<Renderer>().material = treasureMaterial;
            treasure.GetComponent<Collider>().isTrigger = true;

            var pickup = treasure.AddComponent<TreasurePickup>();
            pickup.manager = manager;
        }

        private void CreateLighting()
        {
            var lightObject = new GameObject("Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.35f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
        }

        private void CreateCamera(Transform target)
        {
            var cameraObject = new GameObject("Island Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 60f;
            cameraObject.AddComponent<AudioListener>();

            var follow = cameraObject.AddComponent<IslandCameraFollow>();
            follow.target = target;
        }

        private static Material MakeMaterial(string name, Color color)
        {
            var material = new Material(FindSupportedShader());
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

        private static Shader FindSupportedShader()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader != null)
            {
                return shader;
            }

            shader = Shader.Find("Standard");
            if (shader != null)
            {
                return shader;
            }

            return Shader.Find("Diffuse");
        }
    }
}
