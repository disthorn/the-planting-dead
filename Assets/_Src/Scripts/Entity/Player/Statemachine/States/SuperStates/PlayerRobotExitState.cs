using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerRobotExitState : PlayerState
    {
        public PlayerRobotExitState(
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

            _controller.SetVelocityZero();

            _controller.GhostState.Robot.position = _controller.transform.position;
            var sprite = _controller.GhostState.Robot.GetComponent<SpriteRenderer>();
            sprite.enabled = true;
            sprite.flipX = _controller.Coll.Coll.faceDir switch
            {
                1 => false,
                -1 => true,
                _ => sprite.flipX
            };

            _controller.GhostState.Robot.GetComponent<Rigidbody2D>().bodyType =
                RigidbodyType2D.Dynamic;

            _controller.GhostState.NullRobot();

            _controller.Anim.Play("RobotExit");
        }
    }
}
