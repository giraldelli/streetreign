using System;
using UnityEngine;

namespace StreetsReign.Combat
{
    public enum AttackCategory
    {
        Light,
        Heavy,
        Launcher,
        AirAttack,
        GrabThrow
    }

    [Serializable]
    public class MoveData
    {
        public string moveName = "Jab";
        public AttackCategory category = AttackCategory.Light;
        public float damage = 10f;
        public float range = 1.6f;
        public float hitRadius = 0.85f;
        public float horizontalKnockback = 3.5f;
        public float verticalLaunch = 0f;
        public float hitstunDuration = 0.35f;
        public float startupTime = 0.08f;
        public float activeTime = 0.12f;
        public float recoveryTime = 0.18f;
        public float forwardLunge = 2.5f;
        public float attackJumpForce = 0f;
        public bool keepAirborneOnHit = false;
        public float hitstopDuration = 0.045f;
        public bool causesWallSplat = false;
        public bool causesGroundBounce = false;
        public string attackTrigger = "";
        public string hitReactionTrigger = "Hit";
        public HitboxLimb hitboxLimb = HitboxLimb.BodyForward;
    }

    /// <summary>
    /// Conjunto padrão de golpes estilo Urban Reign (combos direcionais, launcher aéreo e agarrão).
    /// </summary>
    public static class DefaultMoveset
    {
        public static readonly MoveData[] LightCombo =
        {
            new MoveData { moveName = "Jab", category = AttackCategory.Light, damage = 8f, range = 0.85f, hitRadius = 0.42f, horizontalKnockback = 0f, hitstunDuration = 0.32f, startupTime = 0.06f, activeTime = 0.14f, recoveryTime = 0.15f, forwardLunge = 1.0f, attackTrigger = "LightAttack", hitReactionTrigger = "Hit", hitboxLimb = HitboxLimb.LeftHand },
            new MoveData { moveName = "Cross", category = AttackCategory.Light, damage = 11f, range = 0.90f, hitRadius = 0.45f, horizontalKnockback = 0f, hitstunDuration = 0.36f, startupTime = 0.07f, activeTime = 0.16f, recoveryTime = 0.16f, forwardLunge = 1.2f, attackTrigger = "LightAttack2", hitReactionTrigger = "HitRight", hitboxLimb = HitboxLimb.RightHand },
            new MoveData { moveName = "Left Roundhouse Kick", category = AttackCategory.Light, damage = 16f, range = 1.05f, hitRadius = 0.50f, horizontalKnockback = 0f, verticalLaunch = 0f, hitstunDuration = 0.50f, startupTime = 0.10f, activeTime = 0.22f, recoveryTime = 0.24f, forwardLunge = 1.5f, attackTrigger = "LightAttack3", hitReactionTrigger = "Hit3", hitboxLimb = HitboxLimb.LeftFoot },
            new MoveData { moveName = "Inside Crescent Kick", category = AttackCategory.Light, damage = 20f, range = 1.10f, hitRadius = 0.55f, horizontalKnockback = 12.5f, verticalLaunch = 4.2f, hitstunDuration = 0.65f, startupTime = 0.12f, activeTime = 0.24f, recoveryTime = 0.28f, forwardLunge = 1.8f, attackJumpForce = 7.4f, hitstopDuration = 0.095f, causesWallSplat = true, attackTrigger = "LightAttack4", hitReactionTrigger = "UppercutHit", hitboxLimb = HitboxLimb.RightFoot }
        };

        public static readonly MoveData ForwardLight = new MoveData
        {
            moveName = "Forward Rush Knee",
            category = AttackCategory.Light,
            damage = 12f,
            range = 0.95f,
            hitRadius = 0.45f,
            horizontalKnockback = 0f,
            hitstunDuration = 0.40f,
            startupTime = 0.08f,
            activeTime = 0.12f,
            recoveryTime = 0.18f,
            forwardLunge = 2.0f
        };

        public static readonly MoveData BackLight = new MoveData
        {
            moveName = "Backfist Counter",
            category = AttackCategory.Light,
            damage = 13f,
            range = 0.85f,
            hitRadius = 0.48f,
            horizontalKnockback = 0f,
            hitstunDuration = 0.42f,
            startupTime = 0.07f,
            activeTime = 0.12f,
            recoveryTime = 0.20f,
            forwardLunge = 0.8f
        };

        public static readonly MoveData NeutralHeavy = new MoveData
        {
            moveName = "Heavy Hook",
            category = AttackCategory.Heavy,
            damage = 20f,
            range = 0.95f,
            hitRadius = 0.50f,
            horizontalKnockback = 0f,
            verticalLaunch = 2.0f,
            hitstunDuration = 0.55f,
            startupTime = 0.14f,
            activeTime = 0.14f,
            recoveryTime = 0.28f,
            forwardLunge = 1.5f,
            hitstopDuration = 0.085f,
            causesWallSplat = false
        };

        public static readonly MoveData ForwardHeavyLauncher = new MoveData
        {
            moveName = "Launcher Uppercut",
            category = AttackCategory.Launcher,
            damage = 18f,
            range = 0.95f,
            hitRadius = 0.50f,
            horizontalKnockback = 0f,
            verticalLaunch = 10.2f,
            hitstunDuration = 0.72f,
            startupTime = 0.12f,
            activeTime = 0.14f,
            recoveryTime = 0.26f,
            forwardLunge = 1.5f,
            keepAirborneOnHit = true,
            hitstopDuration = 0.09f,
            hitboxLimb = HitboxLimb.RightHand
        };

        public static readonly MoveData BackHeavySweep = new MoveData
        {
            moveName = "Power Sweep",
            category = AttackCategory.Heavy,
            damage = 17f,
            range = 1.05f,
            hitRadius = 0.55f,
            horizontalKnockback = 0f,
            verticalLaunch = 3.5f,
            hitstunDuration = 0.60f,
            startupTime = 0.14f,
            activeTime = 0.14f,
            recoveryTime = 0.28f,
            forwardLunge = 1.0f,
            hitstopDuration = 0.08f,
            causesWallSplat = false
        };

        public static readonly MoveData AirLight = new MoveData
        {
            moveName = "Air Juggle Kick",
            category = AttackCategory.AirAttack,
            damage = 12f,
            range = 1.0f,
            hitRadius = 0.50f,
            horizontalKnockback = 0f,
            verticalLaunch = 5.4f,
            hitstunDuration = 0.48f,
            startupTime = 0.06f,
            activeTime = 0.14f,
            recoveryTime = 0.16f,
            forwardLunge = 1.0f,
            keepAirborneOnHit = true,
            hitstopDuration = 0.05f
        };

        public static readonly MoveData AirHeavySlam = new MoveData
        {
            moveName = "Air Spike Slam",
            category = AttackCategory.AirAttack,
            damage = 22f,
            range = 1.05f,
            hitRadius = 0.55f,
            horizontalKnockback = 0f,
            verticalLaunch = -8.5f,
            hitstunDuration = 0.60f,
            startupTime = 0.10f,
            activeTime = 0.16f,
            recoveryTime = 0.24f,
            forwardLunge = 1.2f,
            hitstopDuration = 0.09f,
            causesGroundBounce = true
        };

        public static readonly MoveData GrabThrow = new MoveData
        {
            moveName = "Suplex Throw",
            category = AttackCategory.GrabThrow,
            damage = 24f,
            range = 0.95f,
            hitRadius = 0.50f,
            horizontalKnockback = 0f,
            verticalLaunch = 5.0f,
            hitstunDuration = 0.75f,
            startupTime = 0.18f,
            activeTime = 0.10f,
            recoveryTime = 0.25f,
            forwardLunge = 0f,
            hitstopDuration = 0.10f,
            causesWallSplat = false,
            causesGroundBounce = true
        };
    }
}
