using Classes.StateMachine;

using UnityEngine;

namespace Enemy {
    public class MeleeEnemy : Enemy {
        [Header("Parameters")]
        [SerializeField] [Range(0.1F, 10F)] private float attackRange = 2F;
        [SerializeField] [Range(1F, 100F)] private float damageAmount;
        [SerializeField] private Enums.DamageType damageType;

        private Structs.DamageComponent _damageComponent;
        private DefaultState _defaultState;
        private AttackState _attackState;
        private RunningState _runningState;
        private TurningState _turningState;
        private StunningState _stunningState;
        private VictoryState _victoryState;

        private new void Start() {
            base.Start();
            _damageComponent.Type = damageType;
            _damageComponent.DamageAmount = damageAmount;
            _defaultState = new DefaultState(this);
            _attackState = new AttackState(this);
            _runningState = new RunningState(this);
            _turningState = new TurningState(this);
            _stunningState = new StunningState(this);
            _victoryState = new VictoryState(this);
            Machine.SetInitialState(_defaultState);
        }

        public override void UpdateState() {
            if (IsDead) {
                return;
            }
            if (IsStunned) {
                Machine?.SetNewState(_stunningState);
            }
            else {
                if (Vector3.Distance(transform.position, Player.transform.position) > detectionRadius) {
                    Machine?.SetNewState(_defaultState);
                }
                else {
                    if (Vector3.Angle(transform.forward, Player.transform.position - transform.position) > 20F) {
                        Machine?.SetNewState(_turningState);
                    }
                    else {
                        if (Vector3.Distance(transform.position, Player.transform.position) > attackRange) {
                            Machine?.SetNewState(_runningState);
                        }
                        else {
                            if (Vector3.Angle(transform.forward, Player.transform.position - transform.position) > 10F) {
                                Machine?.SetNewState(_turningState);
                            }
                            else {
                                Machine?.SetNewState(_attackState);
                            }
                        }
                    }
                }
            }
            if (Player.IsDead) {
                Machine?.SetNewState(_victoryState);
            }
            Machine?.Update();
        }

        public void DealDamage() {
            Classes.Systems.DefenseSystem playerDefense = Player.defense;
            float damageWithDiff = playerDefense.AbsorbDamage(_damageComponent);
            if (damageWithDiff == 0F) {
                return;
            }
            Player.attributes?.DecreaseHealth(damageWithDiff);
        }
    }
}