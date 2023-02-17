using UnityEngine;

namespace Brackeys9
{
    public interface IMovable
    {
        public void Move(Vector2 velocity, bool standingOnPlatform);
    }
}
