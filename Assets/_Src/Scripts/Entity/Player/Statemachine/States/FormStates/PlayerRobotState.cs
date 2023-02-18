using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerRobotState : PlayerState
    {
        public bool IsNextToPlant { get; private set; }
        public Vector2 PlantPos { get; private set; }

        public PlayerRobotState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            foreach (var item in _controller.itemsToHighlight)
            {
                item.DeHighlight();
            }
            _controller.itemsToHighlight.Clear();

            _controller.Anim.runtimeAnimatorController = _controller.RobotAnim;
            _controller.SetVelocityZero();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            var hit = _controller.Coll.PlantRaycastHit();

            IsNextToPlant = hit;

            if (!IsNextToPlant)
                return;

            PlantPos = _controller.plant.position;
        }
    }
}
