using System.Collections.Generic;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests.EditMode
{
    public sealed class DodgeStateTests
    {
        [Test]
        public void DodgeEnablesInvulnerabilityUntilItEnds()
        {
            var dodge = new DodgeState(5f, 0.25f, 0.6f);
            dodge.SetDirection(0f, -1f);

            dodge.Begin();
            Assert.That(dodge.IsInvulnerable, Is.True);
            Assert.That(dodge.Advance(0.25f).Completed, Is.True);
            dodge.End();

            Assert.That(dodge.IsInvulnerable, Is.False);
            Assert.That(dodge.CooldownRemaining, Is.EqualTo(0.6f).Within(0.001f));
        }

        [Test]
        public void DodgeCannotStartDuringCooldownButCanAfterwards()
        {
            var dodge = new DodgeState(5f, 0.25f, 0.6f);
            dodge.Begin();
            dodge.Advance(0.25f);
            dodge.End();

            Assert.That(dodge.CanStart, Is.False);
            dodge.Advance(0.6f);
            Assert.That(dodge.CanStart, Is.True);
        }

        [Test]
        public void ActionControllerInterruptsInterruptibleAction()
        {
            var controller = new ActionController();
            var testAction = new InterruptibleTestAction();
            var dodge = new DodgeState(5f, 0.25f, 0.6f);
            dodge.SetDirection(0f, -1f);

            Assert.That(controller.TryStart(testAction), Is.True);
            Assert.That(controller.TryStart(dodge), Is.True);

            Assert.That(testAction.IsActive, Is.False);
            Assert.That(controller.CurrentAction, Is.SameAs(dodge));
            Assert.That(dodge.IsInvulnerable, Is.True);
        }

        [Test]
        public void DodgeConfigurationKeepsCooldownBelowOneSecondAndHandlesZeros()
        {
            DodgeConfiguration validated = DodgeConfiguration.Validate(new DodgeConfiguration(0f, 0f, 1f));

            Assert.That(validated.Distance, Is.Zero);
            Assert.That(validated.Duration, Is.Zero);
            Assert.That(validated.Cooldown, Is.LessThan(1f));
            Assert.That(new DodgeState(validated.Distance, validated.Duration, validated.Cooldown).CanStart, Is.False);
        }

        [Test]
        public void EventBusPublishesInSubscriptionOrderAndUnsubscribes()
        {
            var eventBus = new EventBus();
            var received = new List<int>();
            System.Action<int> first = value => received.Add(value);
            System.Action<int> second = value => received.Add(value * 2);
            eventBus.Subscribe(first);
            eventBus.Subscribe(second);

            eventBus.Publish(3);
            eventBus.Unsubscribe(first);
            eventBus.Publish(4);

            CollectionAssert.AreEqual(new[] { 3, 6, 8 }, received);
        }
    }
}
