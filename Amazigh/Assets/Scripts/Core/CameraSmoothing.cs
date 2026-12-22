using System;

namespace LegendesAmazighes.Core
{
    /// <summary>
    /// Lissage du suivi de caméra, indépendant du nombre d'images par seconde
    /// et de Unity
    /// </summary>
    public static class CameraSmoothing
    {
        private const float ReferenceFrameRate = 60f;

        /// <summary>
        /// Fraction de la distance à parcourir pendant cette image (à passer à Lerp).
        /// smoothing = part de la distance qui reste après 1/60 s :
        /// 0 = suivi instantané, proche de 1 = suivi très lent.
        /// </summary>
        public static float Step(float smoothing, float deltaTime)
        {
            float remaining = Math.Min(Math.Max(smoothing, 0f), 1f);
            return 1f - (float)Math.Pow(remaining, deltaTime * ReferenceFrameRate);
        }
    }
}
