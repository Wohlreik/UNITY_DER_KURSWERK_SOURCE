namespace Classes.StateMachine {
    public class StateMachine {
        private Interfaces.IState _currentState;

        public void SetInitialState(Interfaces.IState state) {
            _currentState = state;
            _currentState?.Enter();
        }
        
        public void SetNewState(Interfaces.IState state) {
            if (_currentState == state) {
                return;
            }
            _currentState?.Exit();
            _currentState = state;
            _currentState?.Enter();
        }

        public void Update() {
            _currentState?.Update();
        }
    }
}