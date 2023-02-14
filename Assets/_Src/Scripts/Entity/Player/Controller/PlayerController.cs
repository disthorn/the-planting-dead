using System.Collections;
using Brackeys9.Entity.Player.Input;
using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerController : EntityController<PlayerStatemachine, PlayerFormStatemachine>
    {
        [SerializeField]
        private string _currentState;

        [SerializeField]
        private string _currentFormState;

        public bool isTransitioning;

        public bool canFlip;

        public PlayerData Data
        {
            get => _data;
        }

        public PlayerCollision Coll { get; private set; }
        public PlayerInputHandler Input { get; private set; }

        public PlayerGhostState GhostState { get; private set; }
        public PlayerRobotState RobotState { get; private set; }
        public PlayerCarryState CarryState { get; private set; }

        public PlayerGhostExitState GhostExitState { get; private set; }
        public PlayerRobotExitState RobotExitState { get; private set; }

        public PlayerIdleState IdleState { get; private set; }
        public PlayerMoveState MoveState { get; private set; }
        public PlayerInAirState InAirState { get; private set; }
        public PlayerJumpState JumpState { get; private set; }

        public SpriteRenderer Sprite { get; private set; }

        public Animator Anim { get; private set; }

        public RuntimeAnimatorController RobotAnim
        {
            get => _robotAnimator;
        }

        public RuntimeAnimatorController GhostAnim
        {
            get => _ghostAnimator;
        }

        [SerializeField]
        private RuntimeAnimatorController _ghostAnimator;

        [SerializeField]
        private RuntimeAnimatorController _robotAnimator;

        [SerializeField]
        private PlayerData _data;

        private void Awake()
        {
            CalculateJump();

            Statemachine = new PlayerStatemachine();
            FormStatemachine = new PlayerFormStatemachine();

            Coll = GetComponent<PlayerCollision>();
            Input = GetComponent<PlayerInputHandler>();
            Sprite = GetComponent<SpriteRenderer>();
            Anim = GetComponent<Animator>();

            InitializeStates();

            FormStatemachine.Initialize(GhostState);
            FormStatemachine.Initialize(this, Coll, Input);

            Statemachine.Initialize(IdleState);
            Statemachine.Initialize(this, Coll, Input);
        }

        public void Move(Vector2 velocity)
        {
            Coll.UpdateRaycastOrigins();
            Coll.Coll.Reset();
            Coll.Coll.velocityOld = velocity;

            if (velocity.y < 0)
                Coll.DescendSlope(ref velocity);

            if (Mathf.Abs(velocity.x) > 0.01f)
                Coll.Coll.faceDir = (int)Mathf.Sign(velocity.x);

            Coll.HorizontalCollision(ref velocity);

            if (velocity.y != 0)
                Coll.VerticalCollision(ref velocity);

            transform.Translate(velocity);
        }

        protected override void FixedUpdate()
        {
            base.FixedUpdate();

            //if (isTransitioning)
            //    return;

            ApplyGravity();

            Move(velocity * Time.fixedDeltaTime);

            RestrictVelocity();
        }

        protected override void Update()
        {
            base.Update();

            if (isTransitioning)
            {
                SetVelocityZero();
            }

            HangTime();

            CalculateGravity();

            CanFlip();

            Flip();

            _currentState = Statemachine.State.ToString()[30..];
            _currentFormState = FormStatemachine.State.ToString()[30..];
        }

        private void CalculateJump()
        {
            _data.maxJumpVelocity = 2 * PlayerData.maxJumpHeight / PlayerData.timeToApex;
            _data.minJumpVelocity = Mathf.Sqrt(
                2 * Mathf.Abs(_data.gravity) * PlayerData.minJumpHeight
            );
        }

        private void RestrictVelocity()
        {
            if (Coll.Coll.below || Coll.Coll.above)
                SetVelocityY(0f);

            if (velocity.y < -30)
                SetVelocityY(-30f);
        }

        private void ApplyGravity()
        {
            velocity.y += _data.gravity * Time.fixedDeltaTime;
        }

        public void CalculateVelocity(float acceleration)
        {
            var targetVelocity = Input.InputX * _data.moveSpeed;

            SetVelocityX(
                Mathf.SmoothDamp(
                    velocity.x,
                    targetVelocity,
                    ref _data.velocitySmoothing,
                    acceleration
                )
            );
        }

        private void CalculateGravity()
        {
            _data.gravity = velocity.y switch
            {
                >= 0 => (-2 * PlayerData.maxJumpHeight) / Mathf.Pow(PlayerData.timeToApex, 2),
                < 0 => (-2 * PlayerData.maxJumpHeight) / Mathf.Pow(PlayerData.timeToApex, 2) * 1.5f,
                _ => _data.gravity
            };
        }

        private void HangTime()
        {
            if (Coll.Coll.below)
            {
                _data.hangTimeCounter = PlayerData.hangTime;
            }
            else
            {
                _data.hangTimeCounter -= Time.deltaTime;
            }
        }

        private void Flip()
        {
            if (!canFlip)
                return;

            Sprite.flipX = Coll.Coll.faceDir switch
            {
                1 => false,
                -1 => true,
                _ => Sprite.flipX
            };
        }

        private void InitializeStates()
        {
            GhostState = new PlayerGhostState(FormStatemachine, Data, this, "Ghost");
            RobotState = new PlayerRobotState(FormStatemachine, Data, this, "Robot");
            CarryState = new PlayerCarryState(FormStatemachine, Data, this, "Carry");

            IdleState = new PlayerIdleState(Statemachine, Data, this, "PlayerIdle");
            MoveState = new PlayerMoveState(Statemachine, Data, this, "PlayerMove");
            InAirState = new PlayerInAirState(Statemachine, Data, this, "PlayerInAir");
            JumpState = new PlayerJumpState(Statemachine, Data, this, "PlayerJump");

            GhostExitState = new PlayerGhostExitState(Statemachine, Data, this, "PlayerJump");
            RobotExitState = new PlayerRobotExitState(Statemachine, Data, this, "PlayerJump");
        }

        public void ToRobot()
        {
            FormStatemachine.ChangeState(RobotState);
            Statemachine.ChangeState(IdleState);

            isTransitioning = false;
        }

        public void ToGhost()
        {
            SetVelocityZero();

            GhostState.Robot.position = transform.position;
            var sprite = GhostState.Robot.GetComponent<SpriteRenderer>();
            sprite.flipX = Coll.Coll.faceDir != 1;
            sprite.enabled = true;

            GhostState.Robot.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;

            GhostState.NullRobot();

            Anim.StopPlayback();
            Anim.runtimeAnimatorController = GhostAnim;

            FormStatemachine.ChangeState(GhostState);
            Statemachine.ChangeState(IdleState);

            isTransitioning = false;
        }

        public void EnterRobot()
        {
            transform.position = GhostState.RobotPos;
            SetVelocityZero();

            var sprite = GhostState.Robot.GetComponent<SpriteRenderer>();
            sprite.enabled = false;

            GhostState.Robot.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;

            Anim.Play("RobotStart");
        }

        public void Die()
        {
            Debug.Log("You died! Please add proper death thank you!");
        }

        public void CanFlip()
        {
            if (Anim.CurrentClipName() == "GhostTurn" || Anim.CurrentClipName() == "RobotTurn")
            {
                canFlip = false;
            }
            else
            {
                canFlip = true;
            }
        }
    }
}
