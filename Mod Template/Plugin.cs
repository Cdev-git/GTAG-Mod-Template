using BepInEx;
using HarmonyLib;
using UnityEngine;
using GorillaLocomotion;
using static Mod_Template.Hoverboard;
using static Mod_Template.PluginInfo;

namespace Mod_Template
{
    [BepInPlugin(Guild, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        private static bool _toggled = false;

        private bool _lastSecondaryButton = false;
        private bool _lastRightGrab = false;

        void Awake()
        {
            Harmony harmony = new Harmony(Guild);
            harmony.PatchAll();

            Logger.LogInfo($"Successfully loaded {Name}!");
        }

        void Update()
        {
            // Spawn a hoverboard once when the right grab is pressed.
            bool rightGrab = ControllerInputPoller.instance.rightGrab;

            if (rightGrab && !_lastRightGrab)
            {
                FreeHoverboardManager.instance.SendDropBoardRPC(
                    GorillaTagger.Instance.rightHandTransform.position,
                    Quaternion.identity,
                    Vector3.zero,
                    Vector3.zero,
                    VRRig.LocalRig.playerColor
                );
            }

            _lastRightGrab = rightGrab;

            // Toggle rainbow mode once when the left secondary button is pressed.
            bool secondaryButton = ControllerInputPoller.instance.leftControllerSecondaryButton;

            if (secondaryButton && !_lastSecondaryButton)
            {
                _toggled = !_toggled;
                Logger.LogInfo($"Rainbow Hoverboard: {(_toggled ? "Enabled" : "Disabled")}");
            }

            _lastSecondaryButton = secondaryButton;

            // Rainbow hoverboard.
            if (_toggled &&
                IsHeld &&
                VRRig.LocalRig.hoverboardVisual != null)
            {
                float time = Time.time * 1.8f;

                Color rainbow = new Color(
                    Mathf.Sin(time) * 0.5f + 0.5f,
                    Mathf.Sin(time + 2f * Mathf.PI / 3f) * 0.5f + 0.5f,
                    Mathf.Sin(time + 4f * Mathf.PI / 3f) * 0.5f + 0.5f
                );

                VRRig.LocalRig.hoverboardVisual.SetIsHeld(
                    IsLeftHanded,
                    Righthandpos,
                    Righthandrot,
                    rainbow
                );
            }
        }
    }
}