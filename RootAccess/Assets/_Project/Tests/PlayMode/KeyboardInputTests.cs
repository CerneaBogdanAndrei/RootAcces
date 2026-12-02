using System.Collections;
using System.Linq;
using NUnit.Framework;
using RootAccess.Core;
using RootAccess.Player;
using RootAccess.Systems;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace RootAccess.Tests.PlayMode
{
    /// <summary>
    /// Real keyboard input through the Input System (a virtual keyboard device, like a player's): the action maps,
    /// <c>InputReader</c> and the player states, with nothing called directly.
    /// </summary>
    public sealed class KeyboardInputTests
    {
        private Keyboard _keyboard;
        private InputSettings.BackgroundBehavior _background;
        private InputSettings.EditorInputBehaviorInPlayMode _editorBehavior;

        [SetUp]
        public void SetUp()
        {
            Assert.IsTrue(ServiceLocator.TryGet(out SessionService session), "SessionService missing.");
            session.UseSaveDirectory(System.IO.Path.Combine(Application.temporaryCachePath, "RootAccessTestSaves"));
            session.ResetSession();
            _background = InputSystem.settings.backgroundBehavior;
            _editorBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            _keyboard = InputSystem.AddDevice<Keyboard>("TestKeyboard");
        }

        [TearDown]
        public void TearDown()
        {
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            InputSystem.settings.backgroundBehavior = _background;
            InputSystem.settings.editorInputBehaviorInPlayMode = _editorBehavior;
            SliceTestUtil.ResetTime();
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator HoldingCtrlAndRight_CrawlsThroughTheVentDuct()
        {
            yield return SliceTestUtil.LoadScene(SceneNames.Level01, "l1_vent");
            PlayerController player = SliceTestUtil.Player;
            yield return SliceTestUtil.WaitUntil(() => player.IsGrounded, 5f, "the player to land");
            float start = player.Position.x;
            bool crouched = false;
            float until = Time.realtimeSinceStartup + 8f;
            while (Time.realtimeSinceStartup < until && player.Position.x < start + 12f)
            {
                Press(Key.D, Key.LeftCtrl);
                crouched |= player.IsCrouching;
                yield return null;
            }

            Press();
            Debug.Log($"[KeyboardInputTests] vent: start {start:0.00}, now {player.Position.x:0.00}, crouched {crouched}, state {player.StateId}");
            Assert.IsTrue(crouched, "Holding Ctrl crouches.");
            Assert.Greater(player.Position.x, start + 12f, "Crouched, the player crawls under the 8 m duct.");
        }

        [UnityTest, Timeout(60000)]
        public IEnumerator WalkingIntoACrate_DoesNotPushIt()
        {
            yield return SliceTestUtil.LoadScene(SceneNames.Level01, "l1_security");
            Rigidbody2D crate = Object.FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None)
                .Where(b => b.name.StartsWith("Crate", System.StringComparison.Ordinal))
                .OrderBy(b => Mathf.Abs(b.position.x - SliceTestUtil.Player.Position.x)).First();
            yield return new WaitForSeconds(0.5f);
            PlayerController player = SliceTestUtil.Player;
            Vector2 before = crate.position;
            player.Respawn(new Vector3(before.x - 1.5f, before.y - 0.4f));
            float until = Time.realtimeSinceStartup + 1.5f;
            while (Time.realtimeSinceStartup < until)
            {
                Press(Key.D);
                yield return null;
            }

            Press();
            Assert.AreEqual(before.x, crate.position.x, 0.05f, "Crates cannot be shoved along (one could jam the vent duct).");
            Assert.Less(player.Position.x, before.x, "The crate stops the player instead.");
        }

        private void Press(params Key[] keys) => InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
    }
}
