using System.Collections;

using UnityEngine;
using UnityEngine.AI;

namespace Enemy {
    public abstract class Enemy : MonoBehaviour, Interfaces.IEnemy {
        private static readonly int Speed = Animator.StringToHash("Speed");
        private static readonly int IsAttack = Animator.StringToHash("IsAttack");
        private static readonly int Hit = Animator.StringToHash("Hit");
        private static readonly int DeathCondition = Animator.StringToHash("Death");
        private static readonly int VictoryTrig = Animator.StringToHash("Victory");

        [Header("Parameters")]
        [SerializeField] [Range(1F, 360F)] private float rotationSpeed = 120F;
        [SerializeField] [Range(1F, 60F)] public float updatesPerSecond = 25F;
        [SerializeField] [Range(1F, 30F)] public float detectionRadius = 10F;
        [SerializeField] [Range(0, 100)] public int experienceForKill = 30;
        [SerializeField] private LayerMask playerLayerMask;

        private NavMeshAgent _agent;
        private Animator _animator;

        protected Player.PlayerLogic Player;
        protected Classes.StateMachine.StateMachine Machine;

        protected bool IsStunned;
        protected bool IsDead;

        public Classes.Systems.EnemyHealthSystem enemyHealthSystem;

        public Vector3 Position => transform.position;
        
        public Player.PlayerLogic PlayerInstance {
            get => Player;
            set => Player = value;
        }

        public Classes.Systems.EnemyHealthSystem HealthSystem {
            get => enemyHealthSystem;
            set => enemyHealthSystem = value;
        }

        protected void Start() {
            _agent = GetComponent<NavMeshAgent>();
            _animator = GetComponent<Animator>();
            Machine = new Classes.StateMachine.StateMachine();
            StartCoroutine(UpdateCall());
        }

        private IEnumerator UpdateCall() {
            while (true) {
                if (IsDead) {
                    break;
                }
                yield return new WaitForSeconds(1F / updatesPerSecond);
                UpdateState();
            }
        }

        private IEnumerator Despawn() {
            yield return new WaitForSeconds(20F);
            Destroy(gameObject);
        }

        public abstract void UpdateState();

        public virtual void MoveTo(Vector3 position) {
            _agent.SetDestination(position);
            _animator.SetFloat(Speed, _agent.velocity.magnitude);
        }

        public virtual void RotateTo(Vector3 rotation) {
            Vector3 direction = rotation - transform.position;
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.LookRotation(direction),
                rotationSpeed / updatesPerSecond
            );
        }

        public virtual void Attack(bool state) {
            _animator.SetFloat(Speed, _agent.velocity.magnitude);
            _animator.SetBool(IsAttack, state);
        }

        public virtual void Death() {
            IsDead = true;
            _animator.SetBool(DeathCondition, true);
            Stop(true);
            PlayerInstance.GainExperience(experienceForKill);
            StartCoroutine(Despawn());
        }

        public virtual void BeginStunning() {
            IsStunned = true;
            _animator.SetTrigger(Hit);
        }

        public virtual void EndStunning() {
            IsStunned = false;
            _agent.isStopped = false;
        }

        public void Stop(bool state) {
            _agent.isStopped = state;
            _animator.SetFloat(Speed, 0F);
            _animator.SetBool(IsAttack, false);
        }

        public void Victory(bool state) {
            Stop(state);
            _animator.SetTrigger(VictoryTrig);
        }

        public void PositionAndRotation(Vector3 spawnPosition, Quaternion spawnRotation) {
            if (NavMesh.SamplePosition(spawnPosition, out var hit, 10f, NavMesh.AllAreas)) {
                if (_agent != null) {
                    _agent.Warp(hit.position);
                }
            }
            transform.position = spawnPosition;
            transform.rotation = spawnRotation;
        }
    }
}