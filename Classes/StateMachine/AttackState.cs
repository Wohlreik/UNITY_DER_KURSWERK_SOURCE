namespace Classes.StateMachine {
    public class AttackState : Interfaces.IState {
        private readonly Enemy.Enemy _enemy;

        public AttackState(Enemy.Enemy enemyInstance) {
            _enemy = enemyInstance;
        }
        
        public void Enter() {
            _enemy.Stop(true);
            _enemy.Attack(true);
        }

        public void Update() {
            _enemy.Attack(true);
        }

        public void Exit() {
            _enemy.Stop(false);
            _enemy.Attack(false);
        }
    }
}