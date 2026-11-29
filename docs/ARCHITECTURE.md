# Архитектура проекта

## Текущее состояние
Проект прошёл аудит этапа 0. Фактически реализованы этапы 3 и 4, частично реализован этап 5, этап 6 отсутствует.

Планируемые сборки по техническому заданию:
- Core — чистая логика, не зависит от UnityEngine-геймплея и Presentation.
- Gameplay — MonoBehaviour-компоненты ввода, движения, камеры и действий.
- Presentation — UI и визуальные реакции.
- Тестовые сборки Edit Mode и Play Mode.

Этап 3 создаёт сцену Sandbox_Arena и конфигурацию камеры как ScriptableObject.

Добавлены сборки:
- Game.Core: чистая валидируемая конфигурация камеры.
- Game.Data: CameraSettings как ScriptableObject.
- Game.Gameplay: ThirdPersonCameraController на Cinemachine и Input System.
- Game.Presentation: сборка для последующих UI-компонентов.
- Game.Tests.EditMode и Game.Tests.PlayMode: тесты этапа 3.

Этап 4 связывает PlayerMotor с CharacterController и PlayerInput. Чистый расчёт ускорения и процента скорости находится в Game.Core; данные скорости находятся в Game.Data.

Композиция камеры дополнена CinemachineCameraOffset для shoulder offset. Параметры дистанции, наклона и смещения остаются в CameraSettings.

Камера дополнительно использует CinemachineHardLookAt для явного наведения на Follow-target. В CinemachineCameraOffset включено PreserveComposition.
