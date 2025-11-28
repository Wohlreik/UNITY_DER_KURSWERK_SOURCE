namespace Classes.StateMachine {
    public class TurningState : Interfaces.IState {
        private readonly Enemy.Enemy _enemy;

        private float _updatesPerSecond;
        
        public TurningState(Enemy.Enemy enemyInstance) {
            _enemy = enemyInstance;
        }
        
        public void Enter() {
            _enemy.Stop(true);
            _updatesPerSecond = _enemy.updatesPerSecond;
            _enemy.updatesPerSecond = 60F;
        }

        public void Update() {
            _enemy.RotateTo(_enemy.PlayerInstance.transform.position);
        }

        public void Exit() {
            _enemy.Stop(true);
            _enemy.updatesPerSecond = _updatesPerSecond;
        }
    }
}