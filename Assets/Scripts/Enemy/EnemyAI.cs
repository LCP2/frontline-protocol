using UnityEngine;
using UnityEngine.AI;

namespace Claude.Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAI : MonoBehaviour, Weapons.IDamageable
    {
        [Header("Stats")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float damage = 15f;
        [SerializeField] private float fireRate = 0.3f;
        [SerializeField] private float accuracy = 0.7f;

        [Header("Detection")]
        [SerializeField] private float detectionRange = 30f;
        [SerializeField] private float fieldOfView = 120f;
        [SerializeField] private float hearingRange = 15f;
        [SerializeField] private float loseTargetTime = 5f;

        [Header("Combat")]
        [SerializeField] private float engageRange = 25f;
        [SerializeField] private float minEngageRange = 5f;
        [SerializeField] private Transform firePoint;

        [Header("Cover")]
        [SerializeField] private float coverSearchRadius = 15f;
        [SerializeField] private float coverStayTime = 4f;
        [SerializeField] private LayerMask coverLayer = 1 << 7; // Cover

        [Header("Patrol")]
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private float patrolWaitTime = 2f;

        private NavMeshAgent agent;
        private float currentHealth;
        private EnemyState state = EnemyState.Idle;
        private Transform target;
        private float nextFireTime;
        private float lastSeenTime;
        private Vector3 lastKnownPosition;
        private int currentPatrolIndex;
        private float stateTimer;
        private bool isDead;
        private Animator animator;

        public float HealthPercent => currentHealth / maxHealth;
        public bool IsDead => isDead;

        private enum EnemyState
        {
            Idle,
            Patrol,
            Alert,
            Combat,
            TakingCover,
            Flanking,
            Dead
        }

        private void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
            currentHealth = maxHealth;
            target = GameObject.FindGameObjectWithTag("Player")?.transform;

            if (patrolPoints.Length > 0)
                state = EnemyState.Patrol;
        }

        private void Update()
        {
            if (isDead) return;

            switch (state)
            {
                case EnemyState.Idle:
                    UpdateIdle();
                    break;
                case EnemyState.Patrol:
                    UpdatePatrol();
                    break;
                case EnemyState.Alert:
                    UpdateAlert();
                    break;
                case EnemyState.Combat:
                    UpdateCombat();
                    break;
                case EnemyState.TakingCover:
                    UpdateCover();
                    break;
                case EnemyState.Flanking:
                    UpdateFlanking();
                    break;
            }

            UpdateAnimator();
        }

        private void UpdateIdle()
        {
            if (CanSeeTarget())
                EnterCombat();
        }

        private void UpdatePatrol()
        {
            if (CanSeeTarget())
            {
                EnterCombat();
                return;
            }

            if (patrolPoints.Length == 0) return;

            if (!agent.hasPath || agent.remainingDistance < 0.5f)
            {
                stateTimer += Time.deltaTime;
                if (stateTimer >= patrolWaitTime)
                {
                    currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                    agent.SetDestination(patrolPoints[currentPatrolIndex].position);
                    stateTimer = 0;
                }
            }
        }

        private void UpdateAlert()
        {
            agent.SetDestination(lastKnownPosition);

            if (CanSeeTarget())
            {
                EnterCombat();
                return;
            }

            if (agent.remainingDistance < 1f)
            {
                stateTimer += Time.deltaTime;
                if (stateTimer > 3f)
                {
                    state = patrolPoints.Length > 0 ? EnemyState.Patrol : EnemyState.Idle;
                    stateTimer = 0;
                }
            }
        }

        private void UpdateCombat()
        {
            if (target == null) return;

            if (CanSeeTarget())
            {
                lastSeenTime = Time.time;
                lastKnownPosition = target.position;
                FaceTarget();

                float distance = Vector3.Distance(transform.position, target.position);

                // Shoot
                if (distance <= engageRange && Time.time >= nextFireTime)
                {
                    Fire();
                    nextFireTime = Time.time + fireRate;
                }

                // Movement during combat
                if (distance < minEngageRange)
                {
                    // Too close, back up
                    Vector3 retreatDir = (transform.position - target.position).normalized;
                    agent.SetDestination(transform.position + retreatDir * 5f);
                }
                else if (distance > engageRange)
                {
                    agent.SetDestination(target.position);
                }
                else
                {
                    agent.SetDestination(transform.position);
                }

                // Take cover when low health
                if (currentHealth / maxHealth < 0.3f)
                {
                    TryTakeCover();
                }
            }
            else
            {
                if (Time.time - lastSeenTime > loseTargetTime)
                {
                    state = EnemyState.Alert;
                    stateTimer = 0;
                }
                else
                {
                    agent.SetDestination(lastKnownPosition);
                }
            }
        }

        private void UpdateCover()
        {
            stateTimer += Time.deltaTime;

            if (CanSeeTarget() && stateTimer > coverStayTime)
            {
                EnterCombat();
                stateTimer = 0;
            }
            else if (stateTimer > coverStayTime * 2f)
            {
                // Leave cover and flank
                state = EnemyState.Flanking;
                stateTimer = 0;
                TryFlank();
            }
        }

        private void UpdateFlanking()
        {
            if (CanSeeTarget())
            {
                EnterCombat();
                return;
            }

            if (!agent.hasPath || agent.remainingDistance < 1f)
            {
                EnterCombat();
            }
        }

        private void EnterCombat()
        {
            state = EnemyState.Combat;
            lastSeenTime = Time.time;
            AlertNearbyEnemies();
        }

        private bool CanSeeTarget()
        {
            if (target == null) return false;

            float distance = Vector3.Distance(transform.position, target.position);
            if (distance > detectionRange) return false;

            Vector3 dirToTarget = (target.position - transform.position).normalized;
            float angle = Vector3.Angle(transform.forward, dirToTarget);

            if (angle > fieldOfView * 0.5f) return false;

            if (Physics.Raycast(transform.position + Vector3.up, dirToTarget, out RaycastHit hit, detectionRange))
            {
                if (hit.transform == target || hit.transform.root == target)
                    return true;
            }

            return false;
        }

        private void FaceTarget()
        {
            if (target == null) return;
            Vector3 direction = (target.position - transform.position).normalized;
            direction.y = 0;
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, 10f * Time.deltaTime);
        }

        private void Fire()
        {
            if (target == null || firePoint == null) return;

            Vector3 direction = (target.position + Vector3.up * 1.5f - firePoint.position).normalized;

            // Accuracy spread
            float spread = (1f - accuracy) * 5f;
            direction += new Vector3(
                Random.Range(-spread, spread),
                Random.Range(-spread, spread),
                Random.Range(-spread, spread)
            ) * 0.01f;

            if (Physics.Raycast(firePoint.position, direction, out RaycastHit hit, engageRange))
            {
                var playerHealth = hit.collider.GetComponentInParent<Player.PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage, direction);
                }
            }
        }

        private void TryTakeCover()
        {
            Collider[] covers = Physics.OverlapSphere(transform.position, coverSearchRadius, coverLayer);

            float bestScore = float.MinValue;
            Vector3 bestCover = transform.position;

            foreach (var cover in covers)
            {
                Vector3 coverPos = cover.ClosestPoint(transform.position);
                float distToEnemy = Vector3.Distance(coverPos, target.position);
                float distToSelf = Vector3.Distance(coverPos, transform.position);

                // Prefer cover that's close to us but far from the enemy
                float score = distToEnemy - distToSelf;

                // Check if actually blocks line of sight
                Vector3 dirToTarget = (target.position - coverPos).normalized;
                if (Physics.Raycast(coverPos, dirToTarget, distToEnemy))
                    score += 10f;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestCover = coverPos;
                }
            }

            agent.SetDestination(bestCover);
            state = EnemyState.TakingCover;
            stateTimer = 0;
        }

        private void TryFlank()
        {
            if (target == null) return;

            Vector3 dirToTarget = (target.position - transform.position).normalized;
            Vector3 flankDir = Vector3.Cross(dirToTarget, Vector3.up) * (Random.value > 0.5f ? 1f : -1f);
            Vector3 flankPos = target.position + flankDir * 10f;

            NavMeshHit navHit;
            if (NavMesh.SamplePosition(flankPos, out navHit, 5f, NavMesh.AllAreas))
                agent.SetDestination(navHit.position);
        }

        private void AlertNearbyEnemies()
        {
            Collider[] nearby = Physics.OverlapSphere(transform.position, hearingRange);
            foreach (var col in nearby)
            {
                var enemy = col.GetComponent<EnemyAI>();
                if (enemy != null && enemy != this && enemy.state < EnemyState.Alert)
                {
                    enemy.lastKnownPosition = lastKnownPosition;
                    enemy.state = EnemyState.Alert;
                }
            }
        }

        public void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (isDead) return;

            currentHealth -= damage;

            if (state < EnemyState.Combat)
            {
                lastKnownPosition = hitPoint - hitNormal * 5f;
                EnterCombat();
            }

            if (currentHealth <= 0)
                Die();
        }

        private void Die()
        {
            isDead = true;
            state = EnemyState.Dead;
            agent.enabled = false;

            if (animator != null)
                animator.SetTrigger("Death");

            var collider = GetComponent<Collider>();
            if (collider != null) collider.enabled = false;

            GameManagement.ScoreManager.Instance?.AddKill();
            Destroy(gameObject, 5f);
        }

        private void UpdateAnimator()
        {
            if (animator == null) return;

            animator.SetFloat("Speed", agent.velocity.magnitude);
            animator.SetBool("InCombat", state == EnemyState.Combat);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, engageRange);
        }
    }
}
