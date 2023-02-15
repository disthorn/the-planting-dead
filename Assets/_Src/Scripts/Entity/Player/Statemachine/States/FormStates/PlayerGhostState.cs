using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerGhostState : PlayerState
    {
        public bool IsNextToRobot { get; private set; }
        public bool IsRobotFlipped { get; private set; }
        public Vector2 RobotPos { get; private set; }

        public PlayerGhostState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            _controller.plant.GetComponent<SpriteRenderer>().sprite = _controller.plant
                .GetComponent<Vegetable>()
                .sprite;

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
            {
                _controller.robot.GetComponent<SpriteRenderer>().sprite = _controller.robot
                    .GetComponent<RobotOff>()
                    .sprite;

                return;
            }

            _controller.robot = _controller.Coll.RobotRaycastHit().transform;

            _controller.robot.GetComponent<SpriteRenderer>().sprite = _controller.robot
                .GetComponent<RobotOff>()
                .highlightSprite;

            IsRobotFlipped = _controller.robot.GetComponent<SpriteRenderer>().flipX;
            RobotPos = _controller.robot.position;
        }
    }
}
