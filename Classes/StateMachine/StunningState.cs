namespace Classes.StateMachine {
    public class StunningState : Interfaces.IState {
        private readonly Enemy.Enemy _enemy;

        public StunningState(Enemy.Enemy enemyInstance) {
            _enemy = enemyInstance;
        }

        public void Enter() {
            _enemy.Stop(true);
        }

        public void Update() {
        }

        public void Exit() {
            _enemy.Stop(false);
        }
    }
}