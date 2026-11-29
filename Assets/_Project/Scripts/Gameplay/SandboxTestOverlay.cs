using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Gameplay
{
    public sealed class SandboxTestOverlay : MonoBehaviour
    {
        private PlayerMotor playerMotor;

        private void Awake()
        {
            if (SceneManager.GetActiveScene().name != "Sandbox_Arena" || (!Application.isEditor && !Debug.isDebugBuild))
            {
                enabled = false;
                return;
            }

            GameObject player = GameObject.Find("Player");
            if (player != null)
                playerMotor = player.GetComponent<PlayerMotor>();
        }

        private void OnGUI()
        {
            if (playerMotor == null)
                return;

            GUILayout.BeginArea(new Rect(12f, 12f, 300f, 174f), GUI.skin.box);
            GUILayout.Label("ТЕСТОВАЯ ПАНЕЛЬ");
            GUILayout.Label("Позиция: " + playerMotor.transform.position.ToString("F1"));
            GUILayout.Label("Скорость: " + playerMotor.CurrentVelocity.magnitude.ToString("F1") + " м/с");
            GUILayout.Label("Действие: " + playerMotor.CurrentActionId);
            GUILayout.Label("Неуязвимость: " + (playerMotor.IsInvulnerable ? "да" : "нет"));
            GUILayout.Label("Откат рывка: " + playerMotor.DodgeCooldownRemaining.ToString("F2") + " с");
            if (GUILayout.Button("Начать прерываемое действие"))
                playerMotor.StartInterruptibleTestAction();
            GUILayout.EndArea();
        }
    }
}
