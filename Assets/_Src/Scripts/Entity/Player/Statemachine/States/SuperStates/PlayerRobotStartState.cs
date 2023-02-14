using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerRobotStartState : PlayerState
    {
        public PlayerRobotStartState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }

        public override void Enter()
        {
            base.Enter();

            if (_controller.GhostState.Robot == null)
                return;

            _controller.transform.position = _controller.GhostState.RobotPos;
            _controller.SetVelocityZero();

            _controller.Coll.Coll.faceDir = _controller.GhostState.IsRobotFlipped switch
            {
                true => -1,
                false => 1
            };

            var sprite = _controller.GhostState.Robot.GetComponent<SpriteRenderer>();
            sprite.enabled = false;

            _controller.GhostState.Robot.GetComponent<Rigidbody2D>().bodyType =
                RigidbodyType2D.Static;

            _controller.Anim.Play("RobotStart");
        }
    }
}
