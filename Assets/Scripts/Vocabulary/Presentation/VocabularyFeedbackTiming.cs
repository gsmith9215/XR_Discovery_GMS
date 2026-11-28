using UnityEngine;

namespace XRDiscovery.Vocabulary
{
    internal static class VocabularyFeedbackTiming
    {
        public const float TintSeconds = .14f;
        private const float MinimumAnswerSeconds = 1.1f;

        public static float ShatterSeconds(bool correct) => correct ? .80f : .65f;

        public static float AnswerSeconds(bool correct) =>
            Mathf.Max(MinimumAnswerSeconds, TintSeconds + ShatterSeconds(correct));
    }
}
