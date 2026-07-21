using UnityEngine;
using GorillaLocomotion;
namespace Mod_Template
{
    public struct Hoverboard
    {
        public static readonly Vector3 Righthandpos = GorillaTagger.Instance.rightHandTransform.position;
        public static readonly Quaternion Righthandrot = GorillaTagger.Instance.rightHandTransform.rotation;
        public static readonly Vector3 Lefthandpos = GorillaTagger.Instance.leftHandTransform.position;
        public static readonly Quaternion Lefthandrot = GorillaTagger.Instance.leftHandTransform.rotation;
        public static readonly bool IsHeld = VRRig.LocalRig.hoverboardVisual.IsHeld;
        public static readonly bool IsLeftHanded = VRRig.LocalRig.hoverboardVisual.IsLeftHanded;
    }
}