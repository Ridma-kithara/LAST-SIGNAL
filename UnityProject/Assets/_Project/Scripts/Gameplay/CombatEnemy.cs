using System;
using System.Collections;
using LastSignal.Core;
using LastSignal.Survival;
using UnityEngine;

namespace LastSignal.Gameplay
{
    /// <summary>
    /// Close-quarters health and reaction layer for a Warden patrol. The patrol
    /// agent owns movement and perception; this component owns the fight: a
    /// real health pool, hit reactions, stagger, a telegraphed melee strike and
    /// a non-lethal "driven off" defeat state that never breaks a mission
    /// trigger. It is attached at runtime by <see cref="CombatBootstrap"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CombatEnemy : MonoBehaviour
    {
        public static readonly System.Collections.Generic.List<CombatEnemy> Active =
            new System.Collections.Generic.List<CombatEnemy>();

        public static event Action<CombatEnemy> Hit;
        public static event Action<CombatEnemy> Defeated;

        [SerializeField, Min(1f)] private float maxHealth = 120f;
        [SerializeField, Min(0f)] private float armor = 0.25f;
        [SerializeField, Min(0f)] private float meleeDamage = 12f;
        [SerializeField, Min(0f)] private float meleeRange = 2.15f;
        [SerializeField, Min(0.1f)] private float meleeCooldown = 1.55f;
        [SerializeField, Min(0f)] private float knockback = 2.4f;

        private float health;
        private float nextMelee;
        private bool staggered;
        private bool defeated;
        private bool windingUp;
        private float staggerUntil;
        private Renderer[] renderers;
        private CharacterController controller;
        private MonoBehaviour agent;
        private PlayerSurvival player;
        private Transform playerTransform;
        private Vector3 knockVelocity;

        public string DisplayName { get; private set; } = "Warden patrol";
        public float Health => health;
        public float MaxHealth => maxHealth;
        public float Health01 => Mathf.Clamp01(health / Mathf.Max(1f, maxHealth));
        public bool IsDefeated => defeated;
        public bool IsStaggered => staggered || Time.time < staggerUntil;
        public bool IsWindingUp => windingUp;

        private void Awake()
        {
            health = maxHealth;
            renderers = GetComponentsInChildren<Renderer>(true);
            controller = GetComponent<CharacterController>();
            if (!Active.Contains(this)) Active.Add(this);
        }

        private void OnDestroy()
        {
            Active.Remove(this);
        }

        public void Configure(string displayName, float newMaxHealth = 120f,
            float newArmor = 0.25f)
        {
            DisplayName = string.IsNullOrEmpty(displayName) ? DisplayName : displayName;
            maxHealth = Mathf.Max(1f, newMaxHealth);
            armor = Mathf.Clamp01(newArmor);
            health = maxHealth;
        }

        private void Update()
        {
            if (defeated) return;
            // Never strike a player who has no control during a cutscene.
            if (CinematicGate.Active || DialogueGate.Active) return;

            if (knockVelocity.sqrMagnitude > 0.0001f && controller != null)
            {
                controller.Move(knockVelocity * Time.deltaTime);
                knockVelocity = Vector3.Lerp(knockVelocity, Vector3.zero, 8f * Time.deltaTime);
            }

            if (staggered && Time.time >= staggerUntil) staggered = false;
            if (staggered || windingUp) return;

            BindPlayer();
            if (player == null || playerTransform == null || player.IsDead) return;
            if (!IsHostile()) return;

            float distance = Vector3.Distance(transform.position, playerTransform.position);
            if (distance > meleeRange || Time.time < nextMelee) return;
            if (Vector3.Angle(transform.forward,
                    playerTransform.position - transform.position) > 70f) return;

            StartCoroutine(MeleeStrike());
        }

        private bool IsHostile()
        {
            if (agent == null) return false;
            var property = agent.GetType().GetProperty("IsAlerted");
            if (property != null && property.PropertyType == typeof(bool))
                return (bool)property.GetValue(agent);
            return false;
        }

        private void BindPlayer()
        {
            if (player != null && playerTransform != null) return;
            var motor = FindAnyObjectByType<LastSignal.Player.ThirdPersonController>();
            if (motor == null) return;
            playerTransform = motor.transform;
            player = motor.GetComponent<PlayerSurvival>();
            if (player == null) player = motor.GetComponentInParent<PlayerSurvival>();
        }

        private IEnumerator MeleeStrike()
        {
            windingUp = true;
            nextMelee = Time.time + meleeCooldown;
            // Telegraph: the player hears and sees the wind-up before damage.
            AudioCue.OneShot("Audio/Combat/SFX_WardenMelee", 0.55f);
            yield return new WaitForSeconds(0.32f);
            windingUp = false;
            if (CinematicGate.Active || DialogueGate.Active) yield break;
            if (defeated || player == null || player.IsDead) yield break;
            if (Vector3.Distance(transform.position, playerTransform.position) > meleeRange + 0.4f)
                yield break;
            player.ApplyDamage(meleeDamage, "melee");
            AudioCue.OneShot("Audio/Combat/SFX_Impact", 0.8f);
            GameNotifications.Show("The Warden's baton connects.");
        }

        /// <summary>Applies a player strike. Returns true when this hit ends the fight.</summary>
        public bool ApplyHit(float damage, Vector3 direction, bool heavy)
        {
            if (defeated) return false;
            float dealt = Mathf.Max(1f, damage * (1f - armor));
            health = Mathf.Max(0f, health - dealt);
            staggerUntil = Time.time + (heavy ? 0.55f : 0.32f);
            staggered = true;
            knockVelocity = direction.normalized * (heavy ? knockback : knockback * 0.55f);

            Flash(new Color(1f, 0.35f, 0.28f, 1f));
            AudioCue.OneShot("Audio/Combat/SFX_EnemyHit", heavy ? 0.9f : 0.65f);
            Hit?.Invoke(this);

            if (agent != null)
                agent.SendMessage("Alert", SendMessageOptions.DontRequireReceiver);

            if (health <= 0f)
            {
                Defeat();
                return true;
            }
            return false;
        }

        private void Defeat()
        {
            if (defeated) return;
            defeated = true;
            health = 0f;
            AudioCue.OneShot("Audio/Combat/SFX_EnemyDeath", 0.9f);
            GameNotifications.Show(DisplayName + " is driven off.");
            Defeated?.Invoke(this);

            if (agent != null)
                agent.SendMessage("CombatDefeat", SendMessageOptions.DontRequireReceiver);
            StartCoroutine(FallOver());
        }

        private IEnumerator FallOver()
        {
            var start = transform.rotation;
            var end = start * Quaternion.Euler(84f, 0f, 0f);
            for (float t = 0f; t < 0.7f; t += Time.deltaTime)
            {
                transform.rotation = Quaternion.Slerp(start, end, t / 0.7f);
                yield return null;
            }
            transform.rotation = end;
            if (controller != null) controller.enabled = false;
        }

        private void Flash(Color color)
        {
            if (renderers == null) return;
            var block = new MaterialPropertyBlock();
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                renderers[i].GetPropertyBlock(block);
                block.SetColor("_BaseColor", color);
                block.SetColor("_Color", color);
                renderers[i].SetPropertyBlock(block);
            }
            StartCoroutine(ClearFlash());
        }

        private IEnumerator ClearFlash()
        {
            yield return new WaitForSeconds(0.14f);
            if (renderers == null) yield break;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                renderers[i].SetPropertyBlock(null);
            }
        }

        /// <summary>Public hook for tests and the HUD.</summary>
        public void SetAgent(MonoBehaviour patrolAgent)
        {
            agent = patrolAgent;
        }
    }
}
