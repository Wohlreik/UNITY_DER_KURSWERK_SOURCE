using UnityEngine;
using UnityEngine.InputSystem;

namespace Player {
    [RequireComponent(typeof(CharacterController))]
    public class PlayerHandling : MonoBehaviour {
        [Header("Parameters")]
        [SerializeField] [Range(0.1F, 3F)] private float rotationSpeed = 1F;
        [SerializeField] [Range(0.1F, 10F)] private float movementTowardsSpeed = 4F;
        [SerializeField] [Range(0.1F, 10F)] private float movementSidestepSpeed = 2F;
        [SerializeField] [Range(0.1F, 3F)] private float acceleration = 1.25F;
        [SerializeField] [Range(0.1F, 13)] private float deceleration = 2F;
        [SerializeField] [Range(1F, 5F)] private float staminaCostForSprint = 3F;
        
        [Header("References")]
        [SerializeField] private InputActionAsset actionAsset;
        [SerializeField] private PlayerLogic player;
        [SerializeField] private PlayerAnimating animating;
        
        private CharacterController _controller;
        private Vector3 _movementZVector, _movementXVector, _movementSummaryVector;
        private Vector3 _cameraOffset;
        private Vector2 _inputMovementVector;
        
        private float _maxSpeedX, _maxSpeedZ;
        private float _currentSpeedX, _currentSpeedZ;
        private float _currentRotation;
        private float _staminaCostForStrike = 4F;
        private bool _canStrike = true;
        private bool _isStrikeEnded;
        private bool _isGrounded;
        private bool _isSprinting;
        private bool _isDead;

        private void Start() {
            _controller = GetComponent<CharacterController>();
            (_maxSpeedX, _maxSpeedZ) = (movementSidestepSpeed, movementTowardsSpeed);
            actionAsset.FindAction("Sprint").performed += OnSprintPerformed;
            actionAsset.FindAction("Sprint").canceled += OnSprintCanceled;
            actionAsset.FindAction("Block").performed += OnBlockPerformed;
            actionAsset.FindAction("Block").canceled += OnBlockCanceled;
        }

        private void OnDisable() {
            actionAsset.FindAction("Sprint").performed -= OnSprintPerformed;
            actionAsset.FindAction("Sprint").canceled -= OnSprintCanceled;
            actionAsset.FindAction("Block").performed -= OnBlockPerformed;
            actionAsset.FindAction("Block").canceled -= OnBlockCanceled;
        }

        private void FixedUpdate() {
            if (_isSprinting) {
                player.attributes.DecreaseStamina(staminaCostForSprint * Time.fixedDeltaTime);
                if (player.attributes.CurrentStamina <= 0F) {
                    _isSprinting = false;
                }
            }
            if (!_isSprinting) {
                player.RecoverStamina();
            }
            if (_isStrikeEnded && player.attributes.CurrentStamina > _staminaCostForStrike) {
                _canStrike = true;
            }
        }
        
        private void LateUpdate() {
            if (!_isDead) {
                ReactOnAnimationState(animating.GetCurrentState());
                ChangeSpeedSmooth();
                MovePlayer(_inputMovementVector);
            }
        }

        private void OnMove(InputValue movementValue) {
            _inputMovementVector = movementValue.Get<Vector2>();
        }

        private void OnLook(InputValue lookValue) {
            _currentRotation += lookValue.Get<Vector2>().x * rotationSpeed / 50F;
        }

        private void OnAttack(InputValue attackValue) {
            if (_canStrike) {
                _isStrikeEnded = false;
                _canStrike = false;
                animating.SetAttackTrigger();
                player.attributes.DecreaseStamina(_staminaCostForStrike);
            }
        }
        
        private void OnBlockPerformed(InputAction.CallbackContext ctx) {
            animating.SetBlockingState(true);
            player.SetBlock(true);
        }

        private void OnBlockCanceled(InputAction.CallbackContext ctx) {
            animating.SetBlockingState(false);
            player.SetBlock(false);
        }

        private void OnSprintPerformed(InputAction.CallbackContext ctx) {
            _isSprinting = true;
        }

        private void OnSprintCanceled(InputAction.CallbackContext ctx) {
            _isSprinting = false;
        }

        private void OnJump(InputValue jumpValue) {
            if (_isGrounded) {
                _isGrounded = false;
                animating.Jump();
            }
        }

        private void OnTriggerEnter(Collider other) {
            if (other.CompareTag("Ground")) {
                animating.SetLandingState(true);
            }
        }

        private void OnTriggerExit(Collider other) {
            if (other.CompareTag("Ground")) {
                animating.SetLandingState(false);
            }
        }
        
        private void MovePlayer(in Vector2 movementVector) {
            _isGrounded = _controller.isGrounded;
            animating.SetSpeed(
                _currentSpeedX / movementSidestepSpeed / (_isSprinting ? 1.0F : 1.1F),
                _currentSpeedZ / movementTowardsSpeed / (_isSprinting ? 1.0F : 1.1F)
            );
            if (_isGrounded && _movementSummaryVector.y < 0F) {
                _movementSummaryVector.y = 0F;
            }
            transform.rotation = Quaternion.Euler(0F, _currentRotation, 0F);
            _movementZVector = new Vector3(0F, 0F, movementVector.y);
            _movementXVector = new Vector3(movementVector.x, 0F, 0F);
            _movementSummaryVector = (_movementXVector + _movementZVector).normalized;
            _movementSummaryVector.y += Physics.gravity.y * Time.deltaTime * 100.0F;
            _movementSummaryVector.z *= _currentSpeedZ < 0 ? -_currentSpeedZ : _currentSpeedZ;
            _movementSummaryVector.x *= _currentSpeedX < 0 ? -_currentSpeedX : _currentSpeedX;
            _movementSummaryVector = transform.TransformDirection(_movementSummaryVector);
            _controller.Move(_movementSummaryVector * Time.deltaTime);
        }

        private void ChangeSpeedSmooth() {
            if (_inputMovementVector.x != 0F) {
                _currentSpeedX = Mathf.Lerp(
                    _currentSpeedX, _inputMovementVector.x * (_isSprinting ? _maxSpeedX : _maxSpeedX / 1.8F),
                    acceleration * Time.deltaTime
                );
            }
            else {
                if (_currentSpeedX != 0F) {
                    _currentSpeedX = Mathf.Lerp(_currentSpeedX, 0F, deceleration * Time.deltaTime);
                }
            }
            if (_inputMovementVector.y != 0F) {
                _currentSpeedZ = Mathf.Lerp(
                    _currentSpeedZ, _inputMovementVector.y * (_isSprinting ? _maxSpeedZ : _maxSpeedZ / 1.8F),
                    deceleration * Time.deltaTime
                );
            }
            else {
                if (_currentSpeedZ != 0F) {
                    _currentSpeedZ = Mathf.Lerp(_currentSpeedZ, 0F, deceleration * Time.deltaTime);
                }
            }
        }

        private void ReactOnAnimationState(Enums.PlayerState state) {
            switch (state) {
                case Enums.PlayerState.Falling: {
                    _maxSpeedX = movementSidestepSpeed / 2F;
                    _maxSpeedZ = movementTowardsSpeed / 2F;
                    break;
                }
                case Enums.PlayerState.Landing: {
                    _currentSpeedX = 0F;
                    _currentSpeedZ = 0F;
                    movementSidestepSpeed = 0F;
                    movementTowardsSpeed = 0F;
                    _maxSpeedX = 0F;
                    _maxSpeedZ = 0F;
                    _isSprinting = false;
                    break;
                }
                case Enums.PlayerState.Moving: {
                    movementSidestepSpeed = 2F;
                    movementTowardsSpeed = 4F;
                    (_maxSpeedX, _maxSpeedZ) = (movementSidestepSpeed, movementTowardsSpeed);
                    break;
                }
                case Enums.PlayerState.Hitting: {
                    movementSidestepSpeed = 0F;
                    movementTowardsSpeed = 0F;
                    break;
                }
            }
        }

        public void ResetStaminaCostForWeapon() {
            switch (animating.animationType) {
                case Enums.WeaponAnimationType.Unarmed:
                    _staminaCostForStrike = 1F;
                    break;
                case Enums.WeaponAnimationType.OneHanded:
                    _staminaCostForStrike = 3F;
                    break;
                case Enums.WeaponAnimationType.TwoHanded:
                    _staminaCostForStrike = 6F;
                    break;
            }
        }

        public void ResetStrikeState() {
            if (!_canStrike && player.attributes.CurrentStamina > _staminaCostForStrike) {
                _canStrike = true;
            }
            _isStrikeEnded = true;
        }
        
        public void DisablePlayer() {
            _isDead = true;
            actionAsset.FindAction("Move").Disable();
            actionAsset.FindAction("Attack").Disable();
            actionAsset.FindAction("Look").Disable();
            actionAsset.FindAction("Sprint").Disable();
            actionAsset.FindAction("Jump").Disable();
            actionAsset.FindAction("Interact").Disable();
        }
        
        public void Jump() {
            animating.SetLandingState(false);
            _isGrounded = false;
        }

        public void JumpEnd() {
            animating.SetLandingState(true);
            _isGrounded = true;
        }
    }
}