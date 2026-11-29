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
    }
}
