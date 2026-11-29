// Fade between seasons and block extra inputs until the new scene is ready
using UnityEngine;
namespace AmbrosJourney.Presentation
{
    // Keep the fade on screen while the old scene closes and the new one opens
    public sealed class SeasonTransition : MonoBehaviour
    {
        static int overlays;
        public static bool Active=>overlays>0;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void Reset()=>overlays=0;
        void OnEnable()=>overlays++;
        void OnDisable()=>overlays=Mathf.Max(0,overlays-1);
    }
}
