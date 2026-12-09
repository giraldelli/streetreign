using UnityEngine;

namespace StreetsReign.Combat
{
    public enum BodyRegion
    {
        Head,
        Torso,
        LeftArm,
        RightArm,
        LeftLeg,
        RightLeg
    }

    /// <summary>
    /// Hurtbox localizada por região do corpo humanoide com multiplicador de dano.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Hurtbox : MonoBehaviour
    {
        [SerializeField] private BodyRegion region = BodyRegion.Torso;
        [SerializeField] private float damageMultiplier = 1f;
        [SerializeField] private CombatantHealth ownerHealth;

        public BodyRegion Region => region;
        public float DamageMultiplier => damageMultiplier;
        public CombatantHealth OwnerHealth => ownerHealth;

        public void Configure(CombatantHealth owner, BodyRegion bodyRegion, float multiplier)
        {
            ownerHealth = owner;
            region = bodyRegion;
            damageMultiplier = multiplier;
        }

        private void Awake()
        {
            if (ownerHealth == null)
            {
                ownerHealth = GetComponentInParent<CombatantHealth>();
            }

            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = region == BodyRegion.Head
                ? new Color(1f, 0.4f, 0.2f, 0.45f)
                : new Color(0.2f, 0.9f, 0.4f, 0.35f);

            if (GetComponent<SphereCollider>() is SphereCollider sc)
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawWireSphere(sc.center, sc.radius);
            }
            else if (GetComponent<CapsuleCollider>() is CapsuleCollider cc)
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawWireCube(cc.center, new Vector3(cc.radius * 2f, cc.height, cc.radius * 2f));
            }
        }

        /// <summary>
        /// Anexa automaticamente as 6 hurtboxes nos ossos Humanoid (ou posições padrão se não houver rig).
        /// </summary>
        public static void EnsureHurtboxes(GameObject fighterRoot)
        {
            if (fighterRoot == null) return;
            if (fighterRoot.GetComponentInChildren<Hurtbox>() != null) return;

            CombatantHealth health = fighterRoot.GetComponent<CombatantHealth>();
            Animator anim = fighterRoot.GetComponentInChildren<Animator>();
            bool hasHumanBones = anim != null && anim.isHuman;

            AttachRegion(fighterRoot.transform, anim, hasHumanBones, health, BodyRegion.Head, HumanBodyBones.Head, new Vector3(0f, 1.65f, 0f), 0.16f, 0.28f, 1.35f);
            AttachRegion(fighterRoot.transform, anim, hasHumanBones, health, BodyRegion.Torso, HumanBodyBones.Chest, new Vector3(0f, 1.22f, 0f), 0.24f, 0.55f, 1.0f);
            AttachRegion(fighterRoot.transform, anim, hasHumanBones, health, BodyRegion.LeftArm, HumanBodyBones.LeftLowerArm, new Vector3(-0.32f, 1.22f, 0f), 0.11f, 0.45f, 0.85f);
            AttachRegion(fighterRoot.transform, anim, hasHumanBones, health, BodyRegion.RightArm, HumanBodyBones.RightLowerArm, new Vector3(0.32f, 1.22f, 0f), 0.11f, 0.45f, 0.85f);
            AttachRegion(fighterRoot.transform, anim, hasHumanBones, health, BodyRegion.LeftLeg, HumanBodyBones.LeftLowerLeg, new Vector3(-0.15f, 0.52f, 0f), 0.13f, 0.65f, 0.9f);
            AttachRegion(fighterRoot.transform, anim, hasHumanBones, health, BodyRegion.RightLeg, HumanBodyBones.RightLowerLeg, new Vector3(0.15f, 0.52f, 0f), 0.13f, 0.65f, 0.9f);
        }

        private static void AttachRegion(
            Transform root,
            Animator anim,
            bool hasHumanBones,
            CombatantHealth owner,
            BodyRegion region,
            HumanBodyBones bone,
            Vector3 fallbackLocalPos,
            float radius,
            float height,
            float multiplier)
        {
            Transform parent = root;
            Vector3 localPos = fallbackLocalPos;

            if (hasHumanBones)
            {
                Transform boneTransform = anim.GetBoneTransform(bone);
                if (boneTransform != null)
                {
                    parent = boneTransform;
                    localPos = Vector3.zero;
                }
            }

            GameObject hbObj = new GameObject($"Hurtbox_{region}");
            hbObj.layer = root.gameObject.layer;
            hbObj.transform.SetParent(parent, false);
            hbObj.transform.localPosition = localPos;
            hbObj.transform.localRotation = Quaternion.identity;

            // Compensa a escala do osso/modelo para manter o tamanho real em metros
            Vector3 lossy = parent.lossyScale;
            float invScale = lossy.y > 0.001f ? 1f / lossy.y : 1f;

            CapsuleCollider col = hbObj.AddComponent<CapsuleCollider>();
            col.isTrigger = true;
            col.radius = radius * invScale;
            col.height = height * invScale;

            Hurtbox hb = hbObj.AddComponent<Hurtbox>();
            hb.Configure(owner, region, multiplier);
        }
    }
}
