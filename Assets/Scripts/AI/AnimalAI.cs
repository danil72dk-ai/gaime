using UnityEngine;

namespace TaigaSurvival.AI
{
    public enum AnimalType
    {
        Wolf,
        Bear,
        Moose,
        Deer,
        Hare,
        Fish
    }

    public class AnimalAI : MonoBehaviour
    {
        [SerializeField] private AnimalType type;
        [SerializeField] private float roamRadius = 35f;
        [SerializeField] private float speed = 2.4f;
        [SerializeField] private float detectionRange = 16f;
        [SerializeField] private Transform player;

        private Vector3 home;
        private Vector3 target;


        public void SetPlayer(Transform value) => player = value;

        private void Start()
        {
            home = transform.position;
            PickNewTarget();
        }

        private void Update()
        {
            if (player != null)
            {
                float dist = Vector3.Distance(transform.position, player.position);
                if (ShouldFlee(dist))
                {
                    FleeFromPlayer();
                    return;
                }

                if (ShouldChase(dist))
                {
                    MoveTo(player.position, speed * 1.35f);
                    return;
                }
            }

            Roam();
        }

        private bool ShouldFlee(float dist)
        {
            return type is AnimalType.Moose or AnimalType.Deer or AnimalType.Hare && dist < detectionRange;
        }

        private bool ShouldChase(float dist)
        {
            return type == AnimalType.Wolf && dist < detectionRange * 0.85f;
        }

        private void FleeFromPlayer()
        {
            Vector3 dir = (transform.position - player.position).normalized;
            Vector3 fleePoint = transform.position + dir * roamRadius;
            MoveTo(fleePoint, speed * 1.4f);
        }

        private void Roam()
        {
            MoveTo(target, speed);
            if (Vector3.Distance(transform.position, target) < 1.8f)
            {
                PickNewTarget();
            }
        }

        private void PickNewTarget()
        {
            Vector2 rand = Random.insideUnitCircle * roamRadius;
            target = home + new Vector3(rand.x, 0f, rand.y);
        }

        private void MoveTo(Vector3 destination, float moveSpeed)
        {
            Vector3 flatDest = new(destination.x, transform.position.y, destination.z);
            transform.position = Vector3.MoveTowards(transform.position, flatDest, moveSpeed * Time.deltaTime);
            Vector3 dir = (flatDest - transform.position).normalized;
            if (dir.sqrMagnitude > 0.01f)
            {
                transform.forward = Vector3.Slerp(transform.forward, dir, Time.deltaTime * 8f);
            }
        }
    }
}
