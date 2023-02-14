using UnityEngine;

namespace Brackeys9
{
    public static class UnityExtensionMethods
    {
        public static string CurrentClipName(this Animator anim)
        {
            return anim.GetCurrentAnimatorClipInfo(0)[0].clip.name;
        }
    }
}
