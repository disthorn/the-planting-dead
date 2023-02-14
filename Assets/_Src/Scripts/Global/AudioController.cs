using UnityEngine;
using FMODUnity;

namespace Brackeys9
{
    public static class AudioController
    {
        public static void PlaySound(EventReference eventReference, Vector3 position)
        {
            RuntimeManager.PlayOneShot(eventReference, position);
        }

        public static void PlaySoundAttached(EventReference eventReference, GameObject gameObject)
        {
            RuntimeManager.PlayOneShotAttached(eventReference, gameObject);
        }
    }
}
