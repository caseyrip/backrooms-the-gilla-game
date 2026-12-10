using UnityEngine;

namespace Gilla
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class MonsterAI : MonoBehaviour
    {
        public float sightRange = 28f, chaseSpeed = 5.8f, patrolSpeed = 1.7f;
        public float hearingRange = 16f;
        private PlayerController target;
        private Vector3 patrolPoint;
        private float nextSearch;

        void Awake()
        {
            transform.localScale = new Vector3(1.1f, 2.2f, 0.7f);
            var mr = gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = new Material(Shader.Find("Standard")) { color = new Color(0.08f, 0.04f, 0.05f) };
            gameObject.AddComponent<MeshFilter>().mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            gameObject.AddComponent<CapsuleCollider>();
            patrolPoint = transform.position;
        }

        void Update()
        {
            var players = FindObjectsOfType<PlayerController>();
            target = null;
            foreach (var p in players)
            {
                float distance = Vector3.Distance(transform.position, p.transform.position);
                if (distance < sightRange)
                {
                    Vector3 to = p.transform.position - transform.position;
                    if (Physics.Raycast(transform.position + Vector3.up, to.normalized, distance) == false) target = p;
                }
                if (distance < hearingRange && p.GetComponent<PlayerController>().Stamina < 90f) target = p;
            }

            if (target)
            {
                Vector3 dir = (target.transform.position - transform.position).normalized;
                transform.position += dir * chaseSpeed * Time.deltaTime;
                transform.rotation = Quaternion.LookRotation(dir);
                if (Vector3.Distance(transform.position, target.transform.position) < 1.5f)
                    GameManager.Instance.KillPlayer(target);
            }
            else
            {
                if (Vector3.Distance(transform.position, patrolPoint) < 1f || Time.time > nextSearch)
                { patrolPoint = transform.position + new Vector3(Random.Range(-12f,12f),0,Random.Range(-12f,12f)); nextSearch = Time.time + 5f; }
                Vector3 dir = (patrolPoint - transform.position).normalized;
                transform.position += dir * patrolSpeed * Time.deltaTime;
                if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(dir);
            }
        }
    }
}
