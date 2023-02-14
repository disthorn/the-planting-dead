using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerGhostState : PlayerState
    {
        public bool IsNextToRobot { get; private set; }
        public bool IsRobotFlipped { get; private set; }
        public Vector2 RobotPos { get; private set; }
        public Transform Robot { get; private set; }

        public PlayerGhostState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }

        public override void Enter()
        {
            base.Enter();

            // _controller.Anim.runtimeAnimatorController = _controller.GhostAnim;
            //
            // if (Robot == null)
            //     return;
            //
            // Robot.position = _controller.transform.position;
            // var sprite = Robot.GetComponent<SpriteRenderer>();
            // sprite.enabled = true;
            // sprite.flipX = _controller.Coll.Coll.faceDir switch
            // {
            //     1 => false,
            //     -1 => true,
            //     _ => sprite.flipX
            // };
            //
            // Robot.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            //
            // Robot = null;
        }

        public override void Exit()
        {
            base.Exit();

            // if (Robot == null)
            //     return;
            //
            // _controller.transform.position = RobotPos;
            // _controller.SetVelocityZero();
            //
            // _controller.Coll.Coll.faceDir = IsRobotFlipped switch
            // {
            //     true => -1,
            //     false => 1
            // };
            //
            // var sprite = Robot.GetComponent<SpriteRenderer>();
            // sprite.enabled = false;
            //
            // Robot.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            IsNextToRobot =
                _controller.Coll.RobotRaycastHit()
                && _controller.Coll.RobotRaycastHit().collider.CompareTag("Robot");

            if (IsNextToRobot)
            {
                Robot = _controller.Coll.RobotRaycastHit().transform;

                IsRobotFlipped = Robot.GetComponent<SpriteRenderer>().flipX;
                RobotPos = Robot.position;
            }
        }

        public void NullRobot()
        {
            Robot = null;
        }
    }
}
