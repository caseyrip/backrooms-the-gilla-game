using UnityEngine;

namespace Gilla
{
    public sealed class BackroomsGenerator : MonoBehaviour
    {
        public int columns = 9, rows = 9;
        public float cellSize = 7f;
        public Material floorMaterial, wallMaterial;

        void Start() => Generate();

        public void Generate()
        {
            floorMaterial = floorMaterial ?? NewMaterial(new Color(0.72f, 0.58f, 0.12f));
            wallMaterial = wallMaterial ?? NewMaterial(new Color(0.82f, 0.75f, 0.38f));

            for (int z = 0; z < rows; z++)
            for (int x = 0; x < columns; x++)
            {
                if (Random.value < 0.12f) continue;
                CreateCube("Floor", new Vector3(x * cellSize, -0.1f, z * cellSize), new Vector3(cellSize, 0.2f, cellSize), floorMaterial);
                if (Random.value < 0.72f) CreateCube("NorthWall", new Vector3(x * cellSize, 1.8f, z * cellSize - cellSize * 0.5f), new Vector3(cellSize, 3.6f, 0.15f), wallMaterial);
                if (Random.value < 0.72f) CreateCube("WestWall", new Vector3(x * cellSize - cellSize * 0.5f, 1.8f, z * cellSize), new Vector3(0.15f, 3.6f, cellSize), wallMaterial);

                if (Random.value < 0.13f)
                {
                    var lamp = new GameObject("FlickeringLamp").AddComponent<Light>();
                    lamp.transform.position = new Vector3(x * cellSize, 3.5f, z * cellSize);
                    lamp.type = LightType.Point; lamp.range = 10f; lamp.intensity = 1.4f;
                    lamp.color = new Color(1f, 0.78f, 0.42f); lamp.gameObject.AddComponent<FlickeringLight>();
                }
            }

            for (int i = 0; i < 3; i++)
                new GameObject("Key" + i).AddComponent<KeyPickup>().transform.position = new Vector3(Random.Range(2f, (columns-2)*cellSize), 0.8f, Random.Range(2f, (rows-2)*cellSize));

            var exit = new GameObject("EmergencyExit").AddComponent<DoorExit>();
            exit.transform.position = new Vector3((columns-1)*cellSize, 1.5f, (rows-1)*cellSize);

            var monster = new GameObject("Gilla").AddComponent<MonsterAI>();
            monster.transform.position = new Vector3((columns-3)*cellSize, 0.2f, (rows-3)*cellSize);
        }

        GameObject CreateCube(string name, Vector3 position, Vector3 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.SetParent(transform); go.transform.position = position; go.transform.localScale = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        static Material NewMaterial(Color color)
        {
            var mat = new Material(Shader.Find("Standard"));
            mat.color = color; mat.SetFloat("_Glossiness", 0.12f); return mat;
        }
    }

    public sealed class FlickeringLight : MonoBehaviour
    {
        private Light lamp; float seed;
        void Awake() { lamp = GetComponent<Light>(); seed = Random.value * 10f; }
        void Update() { lamp.intensity = Mathf.PerlinNoise(Time.time * 8f, seed) > 0.12f ? 1.4f : 0.08f; }
    }
}
