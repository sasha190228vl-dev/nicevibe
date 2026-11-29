using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public sealed class SandboxArenaTests
    {
        [UnityTest]
        public IEnumerator SandboxArena_LoadsCameraAndTarget()
        {
            yield return SceneManager.LoadSceneAsync("Sandbox_Arena");

            Assert.That(GameObject.Find("Player"), Is.Not.Null);
            Assert.That(GameObject.Find("SandboxCamera"), Is.Not.Null);
            Assert.That(GameObject.Find("Main Camera"), Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator PlayerMovesForwardAndStopsAfterRelease()
        {
            yield return SceneManager.LoadSceneAsync("Sandbox_Arena");
            var player = GameObject.Find("Player");
            var motor = player.GetComponent<Game.Gameplay.PlayerMotor>();
            Assert.That(motor, Is.Not.Null);

            Vector3 start = player.transform.position;
            motor.SetMoveInput(Vector2.up);
            yield return new WaitForSeconds(0.5f);
            Assert.That(player.transform.position.z, Is.GreaterThan(start.z));

            motor.SetMoveInput(Vector2.zero);
            yield return new WaitForSeconds(1f);
            Assert.That(motor.CurrentVelocity.magnitude, Is.LessThan(0.1f));
        }
    }
}
