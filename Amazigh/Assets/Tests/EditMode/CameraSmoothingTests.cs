using LegendesAmazighes.Core;
using NUnit.Framework;

namespace LegendesAmazighes.Tests
{
    public class CameraSmoothingTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void ZeroSmoothingFollowsInstantly()
        {
            Assert.That(CameraSmoothing.Step(0f, 1f / 60f), Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void FullSmoothingDoesNotMove()
        {
            Assert.That(CameraSmoothing.Step(1f, 1f / 60f), Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void TwoFramesAt60FpsEqualOneFrameAt30Fps()
        {
            float remainingAfterOne = 1f - CameraSmoothing.Step(0.875f, 1f / 60f);
            float remainingAt30Fps = 1f - CameraSmoothing.Step(0.875f, 1f / 30f);

            Assert.That(remainingAfterOne * remainingAfterOne, Is.EqualTo(remainingAt30Fps).Within(Tolerance));
        }
    }
}
