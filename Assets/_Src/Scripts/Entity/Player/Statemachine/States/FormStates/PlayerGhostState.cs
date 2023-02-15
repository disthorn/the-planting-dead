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
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            _controller.Anim.runtimeAnimatorController = _controller.GhostAnim;
            _controller.SetVelocityZero();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            IsNextToRobot =
                _controller.Coll.RobotRaycastHit()
                && _controller.Coll.RobotRaycastHit().collider.CompareTag("Robot");

            if (!IsNextToRobot)
                return;

            Robot = _controller.Coll.RobotRaycastHit().transform;

            IsRobotFlipped = Robot.GetComponent<SpriteRenderer>().flipX;
            RobotPos = Robot.position;
        }

        public void NullRobot()
        {
            Robot = null;
        }
    }
}
