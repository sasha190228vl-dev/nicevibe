using NUnit.Framework;
using Game.Core;

namespace Game.Tests.EditMode
{
    public sealed class CameraConfigurationTests
    {
        [TestCase(8f, 50f, 48f, 2f, 0.18f, 1f, 0.7f)]
        [TestCase(3f, 20f, 20f, 0.01f, 0f, 0.5f, 0f)]
        [TestCase(30f, 90f, 80f, 20f, 1f, 5f, 2f)]
        public void Validate_ReturnsValuesInsideAllowedRanges(
            float distance,
            float fieldOfView,
            float inclination,
            float sensitivity,
            float smoothing,
            float minimumDistance,
            float shoulderOffset)
        {
            var configuration = CameraConfiguration.Validate(
                new CameraConfiguration(distance, fieldOfView, inclination, sensitivity, smoothing, minimumDistance, shoulderOffset));

            Assert.That(configuration.Distance, Is.InRange(3f, 30f));
            Assert.That(configuration.FieldOfView, Is.InRange(20f, 90f));
            Assert.That(configuration.Inclination, Is.InRange(20f, 80f));
            Assert.That(configuration.HorizontalSensitivity, Is.InRange(0.01f, 20f));
            Assert.That(configuration.Smoothing, Is.InRange(0f, 1f));
            Assert.That(configuration.MinimumDistance, Is.InRange(0.5f, 5f));
        }
    }
}
