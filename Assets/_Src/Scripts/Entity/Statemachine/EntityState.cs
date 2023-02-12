using UnityEngine;

namespace Brackeys9.Entity
{
    public abstract class EntityState
    {
        public string stateName;

        protected string _animationName;

        protected float _startTime;

        protected bool _exitingState;

        protected EntityStatemachine _statemachine;

        public virtual void Enter()
        {
            _exitingState = false;
            _startTime = Time.time;
        }

        public virtual void Exit()
        {
            _exitingState = true;
        }

        public virtual void LogicUpdate() { }

        public virtual void PhysicsUpdate() { }
    }
}
