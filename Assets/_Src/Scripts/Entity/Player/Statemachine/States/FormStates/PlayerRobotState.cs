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

            _controller.Coll.bc.offset = new Vector2(0, -0.3420473f);
            _controller.Coll.bc.size = new Vector2(0.999313f, 1.304193f);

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
