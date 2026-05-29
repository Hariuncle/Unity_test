using System.Collections.Generic;
using UnityEngine;

namespace VRShowroom
{
    /// <summary>
    /// 빈 씬에서 시작해 런타임에 VR 쇼룸 공간 전체를 절차적으로 구성한다.
    /// 바닥, 벽, 조명, 전시 받침대(pedestal), 잡을 수 있는 전시품, 안내 UI 위치를
    /// 코드로 배치하므로 별도의 3D 에셋 없이도 즉시 동작한다.
    ///
    /// 사용법: 빈 GameObject 에 이 스크립트를 붙이고 재생하면 된다.
    /// (XR Origin / Interaction Manager 는 README 의 셋업 절차 참조)
    /// </summary>
    public class ShowroomBootstrapper : MonoBehaviour
    {
        [Header("공간 크기")]
        [Tooltip("쇼룸 바닥의 가로/세로 크기 (미터)")]
        public Vector2 roomSize = new Vector2(12f, 12f);
        [Tooltip("벽 높이 (미터)")]
        public float wallHeight = 3.5f;

        [Header("전시 받침대")]
        [Tooltip("생성할 받침대(전시품) 개수")]
        public int pedestalCount = 5;
        [Tooltip("받침대를 배치할 원형 반경 (미터)")]
        public float pedestalRingRadius = 3.5f;
        [Tooltip("받침대 높이 (미터)")]
        public float pedestalHeight = 0.9f;

        [Header("머티리얼 색상 팔레트")]
        public Color floorColor = new Color(0.18f, 0.19f, 0.22f);
        public Color wallColor = new Color(0.92f, 0.92f, 0.95f);
        public Color pedestalColor = new Color(0.30f, 0.32f, 0.38f);

        public readonly List<GameObject> SpawnedExhibits = new List<GameObject>();

        private Transform _root;

        private void Start()
        {
            BuildRoom();
        }

        /// <summary>쇼룸 전체를 구성한다. 중복 호출 시 기존 것을 지우고 다시 만든다.</summary>
        public void BuildRoom()
        {
            if (_root != null)
            {
                Destroy(_root.gameObject);
                SpawnedExhibits.Clear();
            }

            _root = new GameObject("ShowroomRoot").transform;
            _root.SetParent(transform, false);

            CreateFloor();
            CreateWalls();
            CreateAmbientLighting();
            CreatePedestals();
        }

        private void CreateFloor()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Floor";
            floor.transform.SetParent(_root, false);
            const float kUnityPlaneDefaultSize = 10f;
            floor.transform.localScale = new Vector3(
                roomSize.x / kUnityPlaneDefaultSize, 1f, roomSize.y / kUnityPlaneDefaultSize);
            ApplyColor(floor, floorColor, smoothness: 0.1f);
            floor.tag = "Untagged";
        }

        private void CreateWalls()
        {
            float halfX = roomSize.x * 0.5f;
            float halfZ = roomSize.y * 0.5f;
            float h = wallHeight;

            CreateWall("Wall_North", new Vector3(0f, h * 0.5f, halfZ), new Vector3(roomSize.x, h, 0.15f));
            CreateWall("Wall_South", new Vector3(0f, h * 0.5f, -halfZ), new Vector3(roomSize.x, h, 0.15f));
            CreateWall("Wall_East", new Vector3(halfX, h * 0.5f, 0f), new Vector3(0.15f, h, roomSize.y));
            CreateWall("Wall_West", new Vector3(-halfX, h * 0.5f, 0f), new Vector3(0.15f, h, roomSize.y));
        }

        private void CreateWall(string wallName, Vector3 position, Vector3 scale)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = wallName;
            wall.transform.SetParent(_root, false);
            wall.transform.localPosition = position;
            wall.transform.localScale = scale;
            ApplyColor(wall, wallColor, smoothness: 0.05f);
        }

        private void CreateAmbientLighting()
        {
            var sunGo = new GameObject("KeyLight");
            sunGo.transform.SetParent(_root, false);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            sun.color = new Color(1f, 0.96f, 0.9f);
            sunGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            sun.shadows = LightShadows.Soft;

            var fillGo = new GameObject("FillLight");
            fillGo.transform.SetParent(_root, false);
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.intensity = 0.8f;
            fill.range = Mathf.Max(roomSize.x, roomSize.y);
            fill.color = new Color(0.7f, 0.8f, 1f);
            fillGo.transform.localPosition = new Vector3(0f, wallHeight - 0.2f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.36f, 0.4f);
        }

        private void CreatePedestals()
        {
            for (int i = 0; i < pedestalCount; i++)
            {
                float angle = (360f / pedestalCount) * i * Mathf.Deg2Rad;
                Vector3 basePos = new Vector3(
                    Mathf.Cos(angle) * pedestalRingRadius,
                    0f,
                    Mathf.Sin(angle) * pedestalRingRadius);

                var pedestal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pedestal.name = $"Pedestal_{i}";
                pedestal.transform.SetParent(_root, false);
                pedestal.transform.localPosition = basePos + new Vector3(0f, pedestalHeight * 0.5f, 0f);
                pedestal.transform.localScale = new Vector3(0.7f, pedestalHeight * 0.5f, 0.7f);
                ApplyColor(pedestal, pedestalColor, smoothness: 0.2f);

                var exhibit = SpawnExhibit(i);
                exhibit.transform.SetParent(_root, false);
                exhibit.transform.localPosition = basePos + new Vector3(0f, pedestalHeight + 0.25f, 0f);
                SpawnedExhibits.Add(exhibit);
            }
        }

        /// <summary>
        /// 인덱스에 따라 서로 다른 모양/색의 전시품을 생성한다.
        /// GrabbableObject 를 붙여 잡기/던지기 인터랙션을 가능하게 한다.
        /// </summary>
        private GameObject SpawnExhibit(int index)
        {
            PrimitiveType[] shapes =
            {
                PrimitiveType.Cube,
                PrimitiveType.Sphere,
                PrimitiveType.Capsule,
                PrimitiveType.Cylinder
            };
            var shape = shapes[index % shapes.Length];

            var go = GameObject.CreatePrimitive(shape);
            go.name = $"Exhibit_{index}";
            go.transform.localScale = Vector3.one * 0.35f;

            // 색상은 HSV 로 균등 분배해 다채롭게
            float hue = (index / (float)Mathf.Max(1, pedestalCount));
            Color exhibitColor = Color.HSVToRGB(hue, 0.65f, 0.95f);
            ApplyColor(go, exhibitColor, smoothness: 0.6f, metallic: 0.3f);

            var rb = go.GetComponent<Rigidbody>();
            if (rb == null) rb = go.AddComponent<Rigidbody>();
            rb.mass = 1f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            go.AddComponent<GrabbableObject>();

            return go;
        }

        /// <summary>URP/Built-in 양쪽에서 무난하게 동작하도록 머티리얼 색을 입힌다.</summary>
        private static void ApplyColor(GameObject go, Color color, float smoothness = 0.5f,
            float metallic = 0f)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null) return;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            var mat = new Material(shader);
            // URP 와 Built-in 은 컬러/스무스니스 프로퍼티 이름이 달라 양쪽 모두 설정한다.
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);

            renderer.material = mat;
        }
    }
}
