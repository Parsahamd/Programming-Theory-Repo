using UnityEngine;

namespace FarmPrototype
{
    // ABSTRACTION: We define what every animal must do, without saying how.
    // The 'abstract' keyword means you can never place this class directly
    // in the scene — only Sheep and Goat (the concrete classes) can be used.
    public abstract class Animal : MonoBehaviour
    {
        // ── ENCAPSULATION ──────────────────────────────────────────────────
        // These fields are private. Nobody outside this class can touch them
        // directly. We control access through methods and properties.
        [SerializeField] private float moveSpeed = 1.5f;
        [SerializeField] private float roamRadius = 8f;
        [SerializeField] private float restDuration = 3f;
        [SerializeField] private float roamDuration = 4f;
        [SerializeField] private Vector3 boundaryCenter = Vector3.zero;
        [SerializeField] private Vector2 boundarySize = new Vector2(20f, 20f);

        private Vector3 _targetPosition;
        private float _stateTimer;
        private bool _isResting;
        private bool _isTransitioning; // playing sit/stand up animation

        // Protected: subclasses can read these but still can't break them
        protected Animator Animator { get; private set; }

        // Public read-only property — outside world can check state, not set it
        public bool IsResting => _isResting;

        // ── ABSTRACTION ────────────────────────────────────────────────────
        // Subclasses MUST implement these. Animal doesn't know the details.
        public abstract string AnimalName { get; }
        protected abstract void DoUniqueAction();

        // ── SHARED LOGIC (Inheritance will pass all of this down) ──────────
        protected virtual void Start()
        {
            Animator = GetComponent<Animator>();
            StartRoaming();
        }

        protected virtual void Update()
        {
            _stateTimer -= Time.deltaTime;

            if (_isTransitioning) return; // wait for sit/standup to finish

            if (_isResting)
            {
                if (_stateTimer <= 0f)
                    StartStandingUp();
            }
            else
            {
                MoveTowardTarget();

                if (_stateTimer <= 0f || ReachedTarget())
                    StartResting();
            }
        }

        // ── MOVEMENT ───────────────────────────────────────────────────────
        private void StartRoaming()
        {
            _isResting = false;
            _stateTimer = roamDuration;
            _targetPosition = GetRandomPoint();
            Animator.Play("walk_forward");
            DoUniqueAction(); // POLYMORPHISM: each subclass does its own thing here
        }

        private void MoveTowardTarget()
        {
            Vector3 direction = (_targetPosition - transform.position).normalized;
            direction.y = 0f;

            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
            }

            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }

        private bool ReachedTarget()
        {
            float distanceXZ = Vector2.Distance(
                new Vector2(transform.position.x, transform.position.z),
                new Vector2(_targetPosition.x, _targetPosition.z)
            );
            return distanceXZ < 0.5f;
        }

        private Vector3 GetRandomPoint()
        {
            Vector2 randomCircle = Random.insideUnitCircle * roamRadius;

            float targetX = transform.position.x + randomCircle.x;
            float targetZ = transform.position.z + randomCircle.y;

            // Clamp the target point within the boundary
            targetX = Mathf.Clamp(targetX, boundaryCenter.x - boundarySize.x / 2f, boundaryCenter.x + boundarySize.x / 2f);
            targetZ = Mathf.Clamp(targetZ, boundaryCenter.z - boundarySize.y / 2f, boundaryCenter.z + boundarySize.y / 2f);

            return new Vector3(targetX, transform.position.y, targetZ);
        }

        // ── REST CYCLE ─────────────────────────────────────────────────────
        private void StartResting()
        {
            _isResting = true;
            _isTransitioning = true;
            _stateTimer = restDuration;
            Animator.Play("stand_to_sit");
            Invoke(nameof(FinishSittingDown), 1f); // wait for animation to finish
        }

        private void FinishSittingDown()
        {
            _isTransitioning = false;
        }

        private void StartStandingUp()
        {
            _isTransitioning = true;
            Animator.Play("sit_to_stand");
            Invoke(nameof(FinishStandingUp), 1f);
        }

        private void FinishStandingUp()
        {
            _isTransitioning = false;
            StartRoaming();
        }

        private void OnDrawGizmosSelected()
{
            // Draw the boundary box in yellow
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(
                new Vector3(boundaryCenter.x, transform.position.y, boundaryCenter.z),
                new Vector3(boundarySize.x, 0.1f, boundarySize.y)
            );

            // Draw the roam radius around the animal in cyan
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, roamRadius);
        }
        
    }
    
}