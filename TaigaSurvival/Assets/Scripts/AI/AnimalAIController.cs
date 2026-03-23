using UnityEngine;
using UnityEngine.AI;
using TaigaSurvival.Data;

namespace TaigaSurvival.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class AnimalAIController : MonoBehaviour
    {
        [SerializeField] private AnimalDefinition definition;
        [SerializeField] private Transform player;

        private NavMeshAgent agent;
        private Vector3 spawnPoint;
        private float thinkTimer;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            spawnPoint = transform.position;
            if (definition != null)
                agent.speed = definition.moveSpeed;
        }

        private void Update()
        {
            if (definition == null || player == null) return;

            thinkTimer -= Time.deltaTime;
            if (thinkTimer > 0f) return;
            thinkTimer = Random.Range(0.5f, 1.5f);

            float distance = Vector3.Distance(transform.position, player.position);
            switch (definition.behaviorType)
            {
                case AnimalBehaviorType.PackPredator:
                    HandlePackPredator(distance);
                    break;
                case AnimalBehaviorType.TerritorialPredator:
                    HandleTerritorialPredator(distance);
                    break;
                case AnimalBehaviorType.Herbivore:
                    HandleHerbivore(distance);
                    break;
                case AnimalBehaviorType.Fish:
                    PatrolWater();
                    break;
            }
        }

        private void HandlePackPredator(float distance)
        {
            if (distance < definition.detectionRange)
                agent.SetDestination(player.position);
            else
                Wander(spawnPoint, definition.territoryRadius);
        }

        private void HandleTerritorialPredator(float distance)
        {
            float toSpawn = Vector3.Distance(transform.position, spawnPoint);
            if (distance < definition.detectionRange && toSpawn < definition.territoryRadius)
                agent.SetDestination(player.position);
            else
                Wander(spawnPoint, definition.territoryRadius * 0.7f);
        }

        private void HandleHerbivore(float distance)
        {
            if (distance < definition.detectionRange)
            {
                Vector3 escapeDir = (transform.position - player.position).normalized;
                agent.SetDestination(transform.position + escapeDir * definition.territoryRadius);
            }
            else
            {
                Wander(spawnPoint, definition.territoryRadius);
            }
        }

        private void PatrolWater() => Wander(spawnPoint, definition.territoryRadius);

        private void Wander(Vector3 center, float radius)
        {
            Vector2 rnd = Random.insideUnitCircle * radius;
            Vector3 target = new(center.x + rnd.x, center.y, center.z + rnd.y);
            agent.SetDestination(target);
        }
    }
}
