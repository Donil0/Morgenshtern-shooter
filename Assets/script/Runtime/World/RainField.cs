using UnityEngine;
using UnityEngine.Rendering;

namespace Morgen
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class RainField : MonoBehaviour
    {
        [SerializeField, Min(8f)] private float fieldWidth = 26f;
        [SerializeField, Min(1f)] private float fieldHeight = 17f;
        [SerializeField, Range(64, 4096)] private int streaks = 2350;
        [SerializeField, Range(0, 700)] private int splashes = 310;

        private static readonly int Field = Shader.PropertyToID("_Field");
        private static readonly int Flash = Shader.PropertyToID("_Flash");
        private static readonly int WeatherTime = Shader.PropertyToID("_WeatherTime");
        private float elapsed;
        private Mesh mesh;
        private MeshRenderer rainRenderer;
        private MaterialPropertyBlock properties;

        private void Awake()
        {
            rainRenderer = GetComponent<MeshRenderer>();
            rainRenderer.shadowCastingMode = ShadowCastingMode.Off;
            rainRenderer.receiveShadows = false;
            rainRenderer.lightProbeUsage = LightProbeUsage.Off;
            rainRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            properties = new MaterialPropertyBlock();
            mesh = CreateMesh();
            GetComponent<MeshFilter>().sharedMesh = mesh;
            SetFlash(0f);
        }

        public void SetFlash(float amount)
        {
            if (properties == null) return;
            properties.SetVector(Field, new Vector4(fieldWidth, transform.position.y, fieldHeight, 0f));
            properties.SetFloat(Flash, amount);
            rainRenderer.SetPropertyBlock(properties);
        }

        public void Advance(float deltaTime)
        {
            elapsed += deltaTime;
            properties.SetFloat(WeatherTime, elapsed);
            rainRenderer.SetPropertyBlock(properties);
        }

        private Mesh CreateMesh()
        {
            // Seeds stay fixed. The vertex shader animates both kinds of precipitation.
            int count = streaks + splashes;
            var seeds = new Vector3[count * 4];
            var corners = new Vector2[seeds.Length];
            var options = new Vector2[seeds.Length];
            var triangles = new int[count * 6];
            var random = new System.Random(1885);
            for (int i = 0; i < count; i++)
            {
                var seed = new Vector3((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble());
                bool splash = i >= streaks;
                var kind = new Vector2(splash ? 1f : 0f, (float)random.NextDouble());
                int v = i * 4;
                for (int j = 0; j < 4; j++)
                {
                    seeds[v + j] = seed;
                    options[v + j] = kind;
                }

                float bottom = splash ? -1f : 0f;
                corners[v] = new Vector2(-1f, bottom);
                corners[v + 1] = new Vector2(1f, bottom);
                corners[v + 2] = new Vector2(-1f, 1f);
                corners[v + 3] = new Vector2(1f, 1f);
                int t = i * 6;
                triangles[t] = v;
                triangles[t + 1] = v + 1;
                triangles[t + 2] = v + 2;
                triangles[t + 3] = v + 1;
                triangles[t + 4] = v + 3;
                triangles[t + 5] = v + 2;
            }

            var result = new Mesh { name = "Rain and ground impacts" };
            result.vertices = seeds;
            result.uv = corners;
            result.uv2 = options;
            result.triangles = triangles;
            // Rendering positions follow the camera across the arena in the vertex shader.
            result.bounds = new Bounds(Vector3.zero, new Vector3(280f, 140f, 280f));
            result.UploadMeshData(true);
            return result;
        }

        private void OnDestroy()
        {
            if (mesh) Destroy(mesh);
        }
    }
}
