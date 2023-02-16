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

            _controller.Coll.bc.offset = new Vector2(-0.03016f, -0.12503f);
            _controller.Coll.bc.size = new Vector2(0.562730f, 1.749935f);

            // _controller.plant.GetComponent<SpriteRenderer>().sprite = _controller.plant
            //     .GetComponent<Vegetable>()
            //     .sprite;

            _controller.Anim.runtimeAnimatorController = _controller.GhostAnim;
            _controller.SetVelocityZero();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            var hits = _controller.Coll.RobotRaycastHit();

            foreach (var hit in hits)
            {
                if (hit.collider.CompareTag("Robot"))
                {
                    IsNextToRobot = true;
                    _controller.robot = hit.transform;
                }
                else
                {
                    IsNextToRobot = false;
                }
            }

            // IsNextToRobot =
            //     _controller.Coll.RobotRaycastHit()
            //     && _controller.Coll.RobotRaycastHit().collider.CompareTag("Robot");

            if (!IsNextToRobot)
            {
                // _controller.robot.GetComponent<SpriteRenderer>().sprite = _controller.robot
                //     .GetComponent<RobotOff>()
                //     .sprite;

                return;
            }

            //_controller.robot = _controller.Coll.RobotRaycastHit().transform;

            // _controller.robot.GetComponent<SpriteRenderer>().sprite = _controller.robot
            //     .GetComponent<RobotOff>()
            //     .highlightSprite;

            IsRobotFlipped = _controller.robot.GetComponent<SpriteRenderer>().flipX;
            RobotPos = _controller.robot.position;
        }
    }
}
