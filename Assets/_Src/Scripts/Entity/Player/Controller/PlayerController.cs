using System;
using System.Collections;
using System.Collections.Generic;
using Brackeys9.Entity.Player.Input;
using UnityEngine;
using UnityEngine.Events;

namespace Brackeys9.Entity.Player
{
    public class PlayerController
        : EntityController<PlayerStatemachine, PlayerFormStatemachine>,
            IMovable
    {
        public bool canMove;

        public Transform plant;
        public Transform robot;

        [SerializeField]
        private string _currentState;

        [SerializeField]
        private string _currentFormState;

        public bool isTransitioning;

        public bool canFlip;

        [SerializeField]
        private Vector2 _plantOffset;

        [SerializeField]
        private Vector2 _throwVelocity;

        public List<IInteractable> itemsToHighlight;

        [SerializeField]
        private UnityEvent _reloaded;

        public bool isCornerCorrecting;

        public GameObject ui;

        public PlayerData Data
        {
            get => _data;
        }

        public PlayerCollision Coll { get; private set; }
        public PlayerInputHandler Input { get; private set; }

        public PlayerGhostState GhostState { get; private set; }
        public PlayerRobotState RobotState { get; private set; }
        public PlayerCarryState CarryState { get; private set; }
        public PlayerDeadState DeadState { get; private set; }

        public PlayerGhostExitState GhostExitState { get; private set; }
        public PlayerRobotExitState RobotExitState { get; private set; }
        public PlayerPlaceDownState PlaceDownState { get; private set; }
        public PlayerPickUpState PickUpState { get; private set; }
        public PlayerThrowState ThrowState { get; private set; }

        public PlayerIdleState IdleState { get; private set; }
        public PlayerMoveState MoveState { get; private set; }
        public PlayerInAirState InAirState { get; private set; }
        public PlayerJumpState JumpState { get; private set; }

        public SpriteRenderer Sprite { get; private set; }

        public Animator Anim { get; private set; }

        public PlayerAudioController Audio { get; private set; }

        public ParticleSystem ParticleSystem { get; private set; }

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

            itemsToHighlight = new List<IInteractable>();

            Statemachine = new PlayerStatemachine();
            FormStatemachine = new PlayerFormStatemachine();

            Coll = GetComponent<PlayerCollision>();
            Input = GetComponent<PlayerInputHandler>();
            Sprite = GetComponent<SpriteRenderer>();
            Anim = GetComponent<Animator>();
            Audio = GetComponent<PlayerAudioController>();
            ParticleSystem = GetComponentInChildren<ParticleSystem>();

            Coll.collisionMask = _data.ghostCollisionMask;

            Anim.runtimeAnimatorController = GhostAnim;

            InitializeStates();

            FormStatemachine.Initialize(GhostState);
            FormStatemachine.Initialize(this, Coll, Input);

            Statemachine.Initialize(IdleState);
            Statemachine.Initialize(this, Coll, Input);
            Invoke(nameof(EnableMovement), 1f);

            if (plant == null)
            {
                plant = GameObject.FindGameObjectWithTag("Vegetable").transform;
            }

            if (robot == null)
            {
                robot = GameObject.FindGameObjectsWithTag("Robot")[0].transform;
            }

            Coll.Coll.faceDir = 1;
            Coll.canCornerCorrect = true;

            ui = GameObject.FindGameObjectWithTag("Restart");
        }

        private void EnableMovement()
        {
            canMove = true;
        }

        public void Move(Vector2 velocity, bool standingOnPlatform)
        {
            Coll.UpdateRaycastOrigins();
            Coll.Coll.Reset();
            Coll.Coll.velocityOld = velocity;

            if (velocity.y < 0)
                Coll.DescendSlope(ref velocity);

            if (!isTransitioning)
            {
                if (standingOnPlatform)
                {
                    if (Input.InputX != 0)
                        Coll.Coll.faceDir = (int)Mathf.Sign(Input.InputX);
                }
                else
                {
                    if (Mathf.Abs(velocity.x) > 0.01f && Input.InputX != 0)
                        Coll.Coll.faceDir = (int)Mathf.Sign(velocity.x);
                }
            }

            Coll.HorizontalCollision(ref velocity);

            if (velocity.y != 0)
                Coll.VerticalCollision(ref velocity);

            transform.Translate(velocity);

            if (standingOnPlatform)
            {
                Coll.Coll.below = true;
            }
        }

        protected override void FixedUpdate()
        {
            base.FixedUpdate();

            ApplyGravity();

            Move(velocity * Time.fixedDeltaTime, false);

            RestrictVelocity();
        }

        protected override void Update()
        {
            base.Update();

            if (Input.ReloadInput)
            {
                var go = GameObject.FindGameObjectWithTag("LevelManager");

                _reloaded.AddListener(go.GetComponent<LevelManager>().Reload);
                _reloaded.Invoke();
                _reloaded.RemoveAllListeners();
            }

            Highlight();

            if (isTransitioning)
            {
                SetVelocityZero();
            }

            HangTime();

            CalculateGravity();

            CanFlip();

            Flip();

            Coll.collisionMask =
                FormStatemachine.State == GhostState
                    ? _data.ghostCollisionMask
                    : _data.robotCollisionMask;

            _currentState = Statemachine.State.ToString()[30..];
            _currentFormState = FormStatemachine.State.ToString()[30..];
        }

        private void Highlight()
        {
            var hit = Coll.HighlightRaycastHit();

            if (hit)
            {
                if (FormStatemachine.State == GhostState && hit.collider.CompareTag("Robot"))
                {
                    itemsToHighlight.Add(hit.transform.GetComponent<IInteractable>());
                }
                else if (
                    FormStatemachine.State == RobotState && hit.collider.CompareTag("Vegetable")
                )
                {
                    itemsToHighlight.Add(hit.transform.GetComponent<IInteractable>());
                }
            }
            else
            {
                foreach (var item in itemsToHighlight)
                {
                    item.DeHighlight();
                }
                itemsToHighlight.Clear();
            }

            foreach (var item in itemsToHighlight)
            {
                item.Highlight();
            }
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
            if (Coll.Coll.below)
            {
                SetVelocityY(0f);
            }

            if (Coll.Coll.above && !isCornerCorrecting)
            {
                SetVelocityY(0f);
            }
            else if (Coll.Coll.above)
            {
                SetVelocityY(velocity.y);
            }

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
            DeadState = new PlayerDeadState(FormStatemachine, Data, this);

            IdleState = new PlayerIdleState(Statemachine, Data, this);
            MoveState = new PlayerMoveState(Statemachine, Data, this);
            InAirState = new PlayerInAirState(Statemachine, Data, this);
            JumpState = new PlayerJumpState(Statemachine, Data, this);

            GhostExitState = new PlayerGhostExitState(Statemachine, Data, this);
            RobotExitState = new PlayerRobotExitState(Statemachine, Data, this);
            PickUpState = new PlayerPickUpState(Statemachine, Data, this);
            PlaceDownState = new PlayerPlaceDownState(Statemachine, Data, this);
            ThrowState = new PlayerThrowState(Statemachine, Data, this);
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

            var sprite = robot.GetComponent<SpriteRenderer>();
            sprite.flipX = Coll.Coll.faceDir != 1;
            sprite.enabled = true;

            robot.GetComponent<RobotOff>().doPhysics = true;
            robot.GetComponent<BoxCollider2D>().enabled = true;
            robot.position = transform.position;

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

            var sprite = robot.GetComponent<SpriteRenderer>();
            sprite.enabled = false;

            robot.GetComponent<RobotOff>().doPhysics = false;
            robot.GetComponent<BoxCollider2D>().enabled = false;

            Anim.Play("RobotStart");
        }

        public void Die()
        {
            FormStatemachine.ChangeState(DeadState);
        }

        public void PickUp()
        {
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

            plant.position = plantPosition;

            FormStatemachine.ChangeState(RobotState);
            Statemachine.ChangeState(IdleState);

            var sprite = plant.GetComponent<SpriteRenderer>();
            sprite.enabled = true;

            plant.GetComponent<BoxCollider2D>().enabled = true;
            plant.GetComponent<Vegetable>().doPhysics = true;

            sprite.flipX = Coll.Coll.faceDir != 1;

            isTransitioning = false;
        }

        public void AddForceToPlant()
        {
            var position = transform.position;

            var plantPos = new Vector2(position.x + (0.2f * Coll.Coll.faceDir), position.y + 0.5f);

            var sprite = plant.GetComponent<SpriteRenderer>();
            sprite.enabled = true;

            plant.position = plantPos;

            var veg = plant.GetComponent<Vegetable>();
            plant.GetComponent<BoxCollider2D>().enabled = true;
            veg.doPhysics = true;

            veg.velocity = Vector2.zero;
            veg.velocity = new Vector2(_throwVelocity.x * Coll.Coll.faceDir, _throwVelocity.y);

            sprite.flipX = Coll.Coll.faceDir != 1;
        }

        public void Throw()
        {
            SetVelocityZero();

            FormStatemachine.ChangeState(RobotState);
            Statemachine.ChangeState(IdleState);

            isTransitioning = false;
        }

        public void DropPlant()
        {
            plant.position = transform.position;

            var sprite = plant.GetComponent<SpriteRenderer>();
            sprite.enabled = true;

            plant.GetComponent<BoxCollider2D>().enabled = true;
            plant.GetComponent<Vegetable>().doPhysics = true;

            sprite.flipX = Coll.Coll.faceDir != 1;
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

        public void CornerCorrect(float distance)
        {
            transform.position += new Vector3(distance, 0, 0);
            Coll.canCornerCorrect = true;
        }
    }
}
