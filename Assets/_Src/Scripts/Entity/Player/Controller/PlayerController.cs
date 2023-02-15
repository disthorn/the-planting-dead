using System;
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

        [SerializeField]
        private Vector2 _plantOffset;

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
        public PlayerPlaceDownState PlaceDownState { get; private set; }
        public PlayerPickUpState PickUpState { get; private set; }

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

        public RuntimeAnimatorController CarryAnim
        {
            get => _carryAnimator;
        }

        [SerializeField]
        private RuntimeAnimatorController _ghostAnimator;

        [SerializeField]
        private RuntimeAnimatorController _robotAnimator;

        [SerializeField]
        private RuntimeAnimatorController _carryAnimator;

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

            Anim.runtimeAnimatorController = GhostAnim;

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
            GhostState = new PlayerGhostState(FormStatemachine, Data, this);
            RobotState = new PlayerRobotState(FormStatemachine, Data, this);
            CarryState = new PlayerCarryState(FormStatemachine, Data, this);

            IdleState = new PlayerIdleState(Statemachine, Data, this);
            MoveState = new PlayerMoveState(Statemachine, Data, this);
            InAirState = new PlayerInAirState(Statemachine, Data, this);
            JumpState = new PlayerJumpState(Statemachine, Data, this);

            GhostExitState = new PlayerGhostExitState(Statemachine, Data, this);
            RobotExitState = new PlayerRobotExitState(Statemachine, Data, this);
            PickUpState = new PlayerPickUpState(Statemachine, Data, this);
            PlaceDownState = new PlayerPlaceDownState(Statemachine, Data, this);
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

        public void PickUp()
        {
            // transform.position = RobotState.PlantPos;
            SetVelocityZero();

            FormStatemachine.ChangeState(CarryState);
            Statemachine.ChangeState(IdleState);

            isTransitioning = false;
        }

        public void Place()
        {
            SetVelocityZero();

            var position = transform.position;

            var plantPosition =
                position + new Vector3(_plantOffset.x * Coll.Coll.faceDir, _plantOffset.y);

            RobotState.Plant.position = plantPosition;

            FormStatemachine.ChangeState(RobotState);
            Statemachine.ChangeState(IdleState);

            var sprite = RobotState.Plant.GetComponent<SpriteRenderer>();
            sprite.enabled = true;

            RobotState.Plant.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;

            sprite.flipX = Coll.Coll.faceDir != 1;
            RobotState.NullPlant();

            isTransitioning = false;
        }

        private void CanFlip()
        {
            if (
                Anim.CurrentClipName() == "GhostTurn"
                || Anim.CurrentClipName() == "RobotTurn"
                || Anim.CurrentClipName() == "CarryTurn"
            )
            {
                canFlip = false;
            }
            else
            {
                canFlip = true;
            }
        }

        private void OnDrawGizmos()
        {
            if (Coll == null)
                return;

            Gizmos.color = Color.cyan;
            Gizmos.DrawCube(
                transform.position
                    + new Vector3(_plantOffset.x * Coll.Coll.faceDir, _plantOffset.y),
                new Vector3(0.2f, 0.2f, 0.2f)
            );
        }
    }
}
