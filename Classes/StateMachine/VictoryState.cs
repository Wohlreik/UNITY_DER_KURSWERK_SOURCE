namespace Classes.StateMachine {
    public class VictoryState : Interfaces.IState {
        private readonly Enemy.Enemy _enemy;

        public VictoryState(Enemy.Enemy enemyInstance) {
            _enemy = enemyInstance;
        }

        public void Enter() {
            _enemy.Attack(false);
            _enemy.Victory(true);
        }

        public void Update() {
            _enemy.Victory(true);
        }

        public void Exit() {
        }
    }
}