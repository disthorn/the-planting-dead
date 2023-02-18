using System;
using UnityEngine;

namespace Brackeys9
{
    public class BackgroundScroll : MonoBehaviour
    {
        [SerializeField]
        private float _x;

        private void Update()
        {
            transform.position += new Vector3(_x * Time.deltaTime, 0);

            if (transform.position.x <= -40f)
            {
                transform.position = new Vector3(40, 0);
            }
        }
    }
}
