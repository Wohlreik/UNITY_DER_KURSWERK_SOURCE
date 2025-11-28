using UnityEngine;
using UnityEngine.Events;

namespace Player {
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimating : MonoBehaviour {
        private static readonly int SpeedX = Animator.StringToHash("SpeedX");
        private static readonly int SpeedZ = Animator.StringToHash("SpeedZ");
        private static readonly int IsLanded = Animator.StringToHash("IsLanded");
        private static readonly int IsBlockUnarmed = Animator.StringToHash("IsBlockUnarmed");
        private static readonly int IsBlockOneHanded = Animator.StringToHash("IsBlockOneHanded");
        private static readonly int IsBlockTwoHanded = Animator.StringToHash("IsBlockTwoHanded");
        private static readonly int JumpTrig = Animator.StringToHash("Jump");
        private static readonly int HitTrig = Animator.StringToHash("Hit");
        private static readonly int Death = Animator.StringToHash("Death");
        private static readonly int IsDead = Animator.StringToHash("IsDead");
        private static readonly int Unarmed = Animator.StringToHash("Unarmed");
        private static readonly int OneHanded = Animator.StringToHash("OneHanded");
        private static readonly int TwoHanded = Animator.StringToHash("TwoHanded");

        [SerializeField] public Enums.WeaponAnimationType animationType;

        [Header("Events")]
        [SerializeField] private UnityEvent weaponChanged;
        [SerializeField] private UnityEvent jump;

        private Animator _animator;
        
        private int _injuredLayerIndex;
        private int _blockingLayerIndex;
        private int _oneHandedLayerIndex;
        private int _twoHandedLayerIndex;
        private bool _isLanded;
        
        private void Start() {
            _animator = GetComponent<Animator>();
            _animator.SetBool(IsLanded, true);
            _injuredLayerIndex = _animator.GetLayerIndex("Injured Layer");
            _oneHandedLayerIndex = _animator.GetLayerIndex("OneHanded Layer");
            _twoHandedLayerIndex = _animator.GetLayerIndex("TwoHanded Layer");
            _blockingLayerIndex = _animator.GetLayerIndex("Blocking");
            animationType = Enums.WeaponAnimationType.Unarmed;
        }

        public void SetSpeed(in float speedX, in float speedZ) {
            _animator.SetFloat(SpeedX, speedX);
            _animator.SetFloat(SpeedZ, speedZ);
        }

        public void SetLandingState(bool isLanding) {
            _isLanded = isLanding;
            _animator.SetBool(IsLanded, isLanding);
        }

        public void SetBlockingState(bool isBlocking) {
            _animator.SetLayerWeight(_blockingLayerIndex, isBlocking ? 1F : 0F);
            switch (animationType) {
                case Enums.WeaponAnimationType.Unarmed: {
                    _animator.SetBool(IsBlockUnarmed, isBlocking);
                    break;
                }
                case Enums.WeaponAnimationType.OneHanded: {
                    _animator.SetBool(IsBlockOneHanded, isBlocking);
                    break;
                }
                case Enums.WeaponAnimationType.TwoHanded: {
                    _animator.SetBool(IsBlockTwoHanded, isBlocking);
                    break;
                }
            }
        }

        public void TakeDamage() {
            _animator.SetTrigger(HitTrig);
        }

        public void SetDeathCondition() {
            _animator.SetLayerWeight(_oneHandedLayerIndex, 0F);
            _animator.SetLayerWeight(_twoHandedLayerIndex, 0F);
            _animator.SetBool(IsDead, true);
        }
        
        public void SetUnarmedAnimationState() {
            animationType = Enums.WeaponAnimationType.Unarmed;
            _animator.SetLayerWeight(_oneHandedLayerIndex, 0F);
            _animator.SetLayerWeight(_twoHandedLayerIndex, 0F);
            weaponChanged?.Invoke();
        }

        public void SetOneHandedAnimationState() {
            animationType = Enums.WeaponAnimationType.OneHanded;
            _animator.SetLayerWeight(_oneHandedLayerIndex, 1F);
            _animator.SetLayerWeight(_twoHandedLayerIndex, 0F);
            weaponChanged?.Invoke();
        }

        public void SetTwoHandedAnimationState() {
            animationType = Enums.WeaponAnimationType.TwoHanded;
            _animator.SetLayerWeight(_oneHandedLayerIndex, 0F);
            _animator.SetLayerWeight(_twoHandedLayerIndex, 1F);
            weaponChanged?.Invoke();
        }

        public void SetAttackTrigger() {
            switch (animationType) {
                case Enums.WeaponAnimationType.Unarmed:
                    _animator.SetTrigger(Unarmed);
                    break;
                case Enums.WeaponAnimationType.OneHanded:
                    _animator.SetTrigger(OneHanded);
                    break;
                case Enums.WeaponAnimationType.TwoHanded:
                    _animator.SetTrigger(TwoHanded);
                    break;
            }
        }

        public void Jump() {
            if (_isLanded) {
                _animator.SetTrigger(JumpTrig);
            }
        }

        public void JumpStart() {
            jump?.Invoke();
        }

        public Enums.PlayerState GetCurrentState() {
            if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Falling")) {
                return Enums.PlayerState.Falling;
            }
            if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Landing")) {
                return Enums.PlayerState.Landing;
            }
            if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Blocking")) {
                return Enums.PlayerState.Blocking;
            }
            return Enums.PlayerState.Moving;
        }
    }
}