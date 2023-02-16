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

            _controller.Coll.bc.offset = new Vector2(0.001019f, -0.12503f);
            _controller.Coll.bc.size = new Vector2(0.999313f, 1.749935f);

            _controller.Anim.runtimeAnimatorController = _controller.RobotAnim;
            _controller.SetVelocityZero();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            var hits = _controller.Coll.PlantRaycastHit();

            foreach (var hit in hits)
            {
                IsNextToPlant = hit.collider.CompareTag("Vegetable");
            }

            // IsNextToPlant =
            //     _controller.Coll.PlantRaycastHit()
            //     && _controller.Coll.PlantRaycastHit().collider.CompareTag("Vegetable");

            if (!IsNextToPlant)
            {
                // _controller.plant.GetComponent<SpriteRenderer>().sprite = _controller.plant
                //     .GetComponent<Vegetable>()
                //     .sprite;

                return;
            }

            PlantPos = _controller.plant.position;

            // _controller.plant.GetComponent<SpriteRenderer>().sprite = _controller.plant
            //     .GetComponent<Vegetable>()
            //     .highlightSprite;
        }
    }
}
