namespace Classes.StateMachine {
    public class DefaultState : Interfaces.IState {
        private readonly Enemy.Enemy _enemy;

        public DefaultState(Enemy.Enemy enemyInstance) {
            _enemy = enemyInstance;
        }
        
        public void Enter() {
            _enemy.Stop(true);
            _enemy.Attack(false);
        }

        public void Update() {
            _enemy.Attack(false);
        }

        public void Exit() {
            _enemy.Stop(false);
        }
    }
}