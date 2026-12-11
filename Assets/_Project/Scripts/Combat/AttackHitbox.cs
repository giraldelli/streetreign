using System.Collections.Generic;
using UnityEngine;

namespace StreetsReign.Combat
{
    public enum HitboxLimb
    {
        BodyForward,
        LeftHand,
        RightHand,
        LeftFoot,
        RightFoot,
        LeftElbow,
        RightElbow,
        LeftKnee,
        RightKnee
    }

    /// <summary>
    /// Colisor de ataque (Hitbox) preso diretamente nos ossos das mãos, pés, cotovelos e joelhos.
    /// </summary>
    [RequireComponent(typeof(SphereCollider))]
    public class AttackHitbox : MonoBehaviour
    {
        [SerializeField] private HitboxLimb limb = HitboxLimb.RightHand;
        [SerializeField] private float worldRadius = 0.22f;

        public HitboxLimb Limb => limb;
        public float WorldRadius => worldRadius;

        private SphereCollider _collider;

        public void Configure(HitboxLimb limbType, float radius)
        {
            limb = limbType;
            worldRadius = radius;
            if (_collider == null) _collider = GetComponent<SphereCollider>();
            if (_collider != null)
            {
                _collider.isTrigger = true;
                float invScale = transform.lossyScale.y > 0.001f ? 1f / transform.lossyScale.y : 1f;
                _collider.radius = radius * invScale;
                _collider.enabled = false;
            }
        }

        public void SetActive(bool active)
        {
            if (_collider == null) _collider = GetComponent<SphereCollider>();
            if (_collider != null) _collider.enabled = active;
        }

        private void OnDrawGizmos()
        {
            if (_collider != null && _collider.enabled)
            {
                Gizmos.color = new Color(1f, 0.15f, 0.15f, 0.7f);
                Gizmos.DrawWireSphere(transform.position, worldRadius);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0.1f, 0.45f);
            Gizmos.DrawWireSphere(transform.position, worldRadius);
        }

        public static Dictionary<HitboxLimb, AttackHitbox> EnsureHitboxes(GameObject fighterRoot)
        {
            var map = new Dictionary<HitboxLimb, AttackHitbox>();
            if (fighterRoot == null) return map;

            foreach (AttackHitbox existing in fighterRoot.GetComponentsInChildren<AttackHitbox>(false))
            {
                map[existing.Limb] = existing;
            }

            if (map.Count > 0) return map;

            Animator anim = fighterRoot.GetComponentInChildren<Animator>();
            bool hasHumanBones = anim != null && anim.isHuman;

            TryAddLimb(map, fighterRoot.transform, anim, hasHumanBones, HitboxLimb.LeftHand, HumanBodyBones.LeftHand, new Vector3(-0.35f, 1.25f, 0.45f), 0.22f);
            TryAddLimb(map, fighterRoot.transform, anim, hasHumanBones, HitboxLimb.RightHand, HumanBodyBones.RightHand, new Vector3(0.35f, 1.25f, 0.45f), 0.22f);
            TryAddLimb(map, fighterRoot.transform, anim, hasHumanBones, HitboxLimb.LeftFoot, HumanBodyBones.LeftFoot, new Vector3(-0.20f, 0.15f, 0.45f), 0.26f);
            TryAddLimb(map, fighterRoot.transform, anim, hasHumanBones, HitboxLimb.RightFoot, HumanBodyBones.RightFoot, new Vector3(0.20f, 0.15f, 0.45f), 0.26f);
            TryAddLimb(map, fighterRoot.transform, anim, hasHumanBones, HitboxLimb.LeftElbow, HumanBodyBones.LeftLowerArm, new Vector3(-0.32f, 1.25f, 0.25f), 0.20f);
            TryAddLimb(map, fighterRoot.transform, anim, hasHumanBones, HitboxLimb.RightElbow, HumanBodyBones.RightLowerArm, new Vector3(0.32f, 1.25f, 0.25f), 0.20f);
            TryAddLimb(map, fighterRoot.transform, anim, hasHumanBones, HitboxLimb.LeftKnee, HumanBodyBones.LeftLowerLeg, new Vector3(-0.18f, 0.55f, 0.30f), 0.22f);
            TryAddLimb(map, fighterRoot.transform, anim, hasHumanBones, HitboxLimb.RightKnee, HumanBodyBones.RightLowerLeg, new Vector3(0.18f, 0.55f, 0.30f), 0.22f);

            return map;
        }

        private static void TryAddLimb(
            Dictionary<HitboxLimb, AttackHitbox> map,
            Transform root,
            Animator anim,
            bool hasHumanBones,
            HitboxLimb limb,
            HumanBodyBones bone,
            Vector3 fallbackPos,
            float radius)
        {
            Transform parent = root;
            Vector3 localPos = fallbackPos;

            if (hasHumanBones)
            {
                Transform boneTransform = anim.GetBoneTransform(bone);
                if (boneTransform != null)
                {
                    parent = boneTransform;
                    localPos = Vector3.zero;
                }
            }

            GameObject obj = new GameObject($"Hitbox_{limb}");
            obj.layer = root.gameObject.layer;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPos;
            obj.transform.localRotation = Quaternion.identity;

            AttackHitbox hb = obj.AddComponent<AttackHitbox>();
            hb.Configure(limb, radius);
            map[limb] = hb;
        }
    }
}
