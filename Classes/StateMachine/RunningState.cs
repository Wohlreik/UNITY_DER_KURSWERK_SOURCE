namespace Classes.StateMachine {
    public class RunningState : Interfaces.IState {
        private readonly Enemy.Enemy _enemy;

        public RunningState(Enemy.Enemy enemyInstance) {
            _enemy = enemyInstance;
        }
        
        public void Enter() {
            _enemy.Stop(false);
            _enemy.MoveTo(_enemy.PlayerInstance.transform.position);
        }

        public void Update() {
            _enemy.MoveTo(_enemy.PlayerInstance.transform.position);
        }

        public void Exit() {
            _enemy.Stop(true);
        }
    }
}