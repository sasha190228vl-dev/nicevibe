using NUnit.Framework;
using Game.Core;

namespace Game.Tests.EditMode
{
    public sealed class MovementCalculatorTests
    {
        [Test]
        public void MoveTowardsAcceleratesToTarget()
        {
            Assert.That(MovementCalculator.MoveTowards(0f, 6f, 40f, 0.1f), Is.EqualTo(4f));
        }

        [Test]
        public void MoveTowardsBrakesToZero()
        {
            Assert.That(MovementCalculator.MoveTowards(6f, 0f, 50f, 0.1f), Is.EqualTo(1f));
        }

        [Test]
        public void MoveTowardsDoesNotExceedTarget()
        {
            Assert.That(MovementCalculator.MoveTowards(5f, 6f, 40f, 1f), Is.EqualTo(6f));
        }

        [Test]
        public void MoveTowardsWithZeroDeltaKeepsSpeed()
        {
            Assert.That(MovementCalculator.MoveTowards(3f, 6f, 40f, 0f), Is.EqualTo(3f));
        }

        [Test]
        public void MoveTowardsWithZeroTargetStops()
        {
            Assert.That(MovementCalculator.MoveTowards(0f, 0f, 50f, 0.1f), Is.EqualTo(0f));
        }

        [TestCase(100f, 6f)]
        [TestCase(50f, 3f)]
        [TestCase(150f, 9f)]
        [TestCase(0f, 0f)]
        public void CalculateAgentSpeedUsesPercent(float percent, float expected)
        {
            Assert.That(MovementCalculator.CalculateAgentSpeed(6f, percent), Is.EqualTo(expected));
        }

        [Test]
        public void CalculateAgentSpeedRejectsNegativePercent()
        {
            Assert.That(MovementCalculator.CalculateAgentSpeed(6f, -10f), Is.EqualTo(0f));
        }
    }
}
