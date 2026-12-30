using UnityEngine;

namespace Game.Runtime
{
    public sealed class SaltStormView : MonoBehaviour
    {
        [SerializeField] private StormClock clock;
        [SerializeField] private ParticleSystem salt;

        private void OnEnable() => clock.StormChanged += Blow;

        private void OnDisable() => clock.StormChanged -= Blow;

        private void Blow(bool isStorming)
        {
            if (isStorming)
                salt.Play();
            else
                salt.Stop();
        }
    }
}
