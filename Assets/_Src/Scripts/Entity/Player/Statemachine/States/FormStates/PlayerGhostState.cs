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

            _controller.Coll.bc.offset = new Vector2(0, -0.12503f);
            _controller.Coll.bc.size = new Vector2(0.562730f, 1.749935f);

            foreach (var item in _controller.itemsToHighlight)
            {
                item.DeHighlight();
            }
            _controller.itemsToHighlight.Clear();

            _controller.Anim.runtimeAnimatorController = _controller.GhostAnim;
            _controller.SetVelocityZero();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            var hit = _controller.Coll.RobotRaycastHit();

            if (hit)
            {
                IsNextToRobot = true;
                _controller.robot = hit.transform;
            }
            else
            {
                IsNextToRobot = false;
            }

            if (!IsNextToRobot)
                return;

            IsRobotFlipped = _controller.robot.GetComponent<SpriteRenderer>().flipX;
            RobotPos = _controller.robot.position;
        }
    }
}
