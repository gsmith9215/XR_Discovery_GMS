using System.Collections;
using UnityEngine;

namespace XRDiscovery.Vocabulary
{
    // BoxVisual belongs to one question. Destroying or hiding that question also stops its effect.
    public sealed class VocabularyGlassBreak : MonoBehaviour
    {
        [SerializeField] private Mesh shards;
        [SerializeField] private Material glass;
        private static readonly int Flight = Shader.PropertyToID("_Flight");
        private static readonly int Burst = Shader.PropertyToID("_Burst");
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        public void Play(Renderer shell, MaterialPropertyBlock tint, Color color, bool correct)
        {
            if (shards != null && glass != null)
                StartCoroutine(Animate(shell, tint, color, correct));
        }

        private IEnumerator Animate(Renderer shell, MaterialPropertyBlock tint, Color color, bool correct)
        {
            // Let the player see the intact box change color before the cracks open.
            yield return new WaitForSecondsRealtime(VocabularyFeedbackTiming.TintSeconds);
            GetComponent<MeshFilter>().sharedMesh = shards;
            shell.sharedMaterial = glass;
            tint.SetColor(BaseColor, color);
            tint.SetFloat(Burst, correct ? 1f : 0f);
            float duration = VocabularyFeedbackTiming.ShatterSeconds(correct);
            float start = Time.unscaledTime;
            float progress;
            do
            {
                progress = Mathf.Clamp01((Time.unscaledTime - start) / duration);
                tint.SetFloat(Flight, progress);
                shell.SetPropertyBlock(tint);
                yield return null;
            } while (progress < 1f);
            shell.enabled = false;
        }
    }
}
