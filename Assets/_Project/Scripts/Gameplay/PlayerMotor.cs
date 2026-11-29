using UnityEngine;
using UnityEngine.InputSystem;
using Game.Core;
using Game.Data;

namespace Game.Gameplay
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour, IInvulnerabilityProvider
    {
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private AgentStats agentStats;
        [SerializeField] private DodgeSettings dodgeSettings;
        [SerializeField] private Transform cameraTransform;

        private CharacterController characterController;
        private Vector3 currentVelocity;
        private Vector2 moveInput;
        private float verticalVelocity;
        private DodgeState dodgeState;
        private ActionController actionController;
        private InterruptibleTestAction testAction;
        private EventBus eventBus;

        public Vector3 CurrentVelocity => currentVelocity;
        public bool IsInvulnerable => dodgeState != null && dodgeState.IsInvulnerable;
        public float DodgeCooldownRemaining => dodgeState != null ? dodgeState.CooldownRemaining : 0f;
        public string CurrentActionId => actionController != null && actionController.CurrentAction != null
            ? actionController.CurrentAction.Id
            : "none";
        public EventBus EventBus => eventBus;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            actionController = new ActionController();
            eventBus = new EventBus();
            if (dodgeSettings != null)
            {
                DodgeConfiguration configuration = dodgeSettings.Configuration;
                dodgeState = new DodgeState(configuration.Distance, configuration.Duration, configuration.Cooldown);
            }
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void OnEnable()
        {
            if (playerInput != null)
                playerInput.onActionTriggered += HandleAction;
        }

        private void OnDisable()
        {
            if (playerInput != null)
                playerInput.onActionTriggered -= HandleAction;
        }

        private void HandleAction(InputAction.CallbackContext context)
        {
            if (context.action.name == "Move")
                moveInput = context.ReadValue<Vector2>();
            else if (context.action.name == "Dodge" && context.performed)
                TryStartDodge();
        }

        public void SetMoveInput(Vector2 input)
        {
            moveInput = input;
        }

        public bool TryStartDodge()
        {
            if (dodgeState == null || !dodgeState.CanStart)
                return false;

            Vector3 direction;
            if (moveInput.sqrMagnitude > 0f && cameraTransform != null)
            {
                Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
                Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
                direction = (forward * moveInput.y + right * moveInput.x).normalized;
            }
            else
            {
                direction = -Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            }

            dodgeState.SetDirection(direction.x, direction.z);
            if (!actionController.TryStart(dodgeState))
                return false;

            eventBus.Publish(new DodgeStartedEvent(dodgeState.Distance));
            return true;
        }

        public bool StartInterruptibleTestAction()
        {
            if (testAction == null)
                testAction = new InterruptibleTestAction();
            return actionController.TryStart(testAction);
        }

        public bool IsTestActionActive => testAction != null && testAction.IsActive;

        private void Update()
        {
            if (dodgeState != null && dodgeState.IsDodging)
            {
                DodgeStep step = dodgeState.Advance(Time.deltaTime);
                Vector3 displacement = new Vector3(dodgeState.DirectionX, 0f, dodgeState.DirectionZ) * step.Distance;
                characterController.Move(displacement);
                currentVelocity = Time.deltaTime > 0f ? displacement / Time.deltaTime : Vector3.zero;

                if (step.Completed)
                {
                    actionController.Complete(dodgeState);
                    eventBus.Publish(new DodgeEndedEvent(dodgeState.Distance));
                }
                return;
            }

            if (dodgeState != null)
                dodgeState.Advance(Time.deltaTime);

            Vector3 desiredDirection = Vector3.zero;
            if (cameraTransform != null)
            {
                Vector3 cameraForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
                Vector3 cameraRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
                desiredDirection = (cameraForward * moveInput.y + cameraRight * moveInput.x).normalized;
            }

            MovementSettings settings = agentStats != null ? agentStats.MovementSettings : null;
            if (settings == null)
                return;

            float finalSpeed = agentStats.CalculateFinalSpeed();
            Vector3 targetVelocity = desiredDirection * finalSpeed;
            Vector3 targetHorizontal = new Vector3(targetVelocity.x, 0f, targetVelocity.z);
            Vector3 currentHorizontal = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
            Vector3 desiredHorizontal = Vector3.ClampMagnitude(targetHorizontal, finalSpeed);

            float acceleration = moveInput.sqrMagnitude > 0f ? settings.Acceleration : settings.Braking;
            float currentSpeed = currentHorizontal.magnitude;
            float targetSpeed = desiredHorizontal.magnitude;
            float nextSpeed = MovementCalculator.MoveTowards(currentSpeed, targetSpeed, acceleration, Time.deltaTime);
            Vector3 nextHorizontal = nextSpeed > 0f
                ? desiredHorizontal.normalized * nextSpeed
                : Vector3.zero;

            if (nextHorizontal.sqrMagnitude > 0f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(nextHorizontal, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, settings.RotationSpeed * Time.deltaTime);
            }

            if (characterController.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            else
                verticalVelocity += Physics.gravity.y * Time.deltaTime;
            currentVelocity = nextHorizontal;
            Vector3 frameMovement = new Vector3(nextHorizontal.x, verticalVelocity, nextHorizontal.z) * Time.deltaTime;
            characterController.Move(frameMovement);
        }
    }
}
