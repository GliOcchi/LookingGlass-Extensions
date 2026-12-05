using RoR2;
using RoR2.UI;
using UnityEngine;

namespace LookingGlassExtensions
{
    internal sealed class EnemyAimCard : MonoBehaviour
    {
        internal HUD Hud;
        internal GameObject Prefab;
        private CharacterBody target;
        private GenericNotification card;
        private float nextSample;
        private float showAfter;
        private float nextRefresh;
        private float aimLostAt = -1f;
        private string description;

        internal void Tick(GenericNotification currentNotification)
        {
            if (!Plugin.Instance.EnemyAimEnabled.Value || !Run.instance || !Hud || !Prefab ||
                !Hud.cameraRigController || !Hud.targetMaster || !Hud.targetMaster.hasAuthority ||
                Hud.targetMaster.playerCharacterMasterController?.networkUser?.localUser == null ||
                currentNotification || Time.timeScale == 0f)
            {
                Clear();
                return;
            }

            float now = Time.unscaledTime;
            if (now < nextSample) return;
            nextSample = now + 0.1f;
            var camera = Hud.cameraRigController;
            var state = camera.currentCameraState;
            var candidate = FindTarget(camera, state, TeamMask.GetEnemyTeams(Hud.targetMaster.teamIndex));
            if (!candidate)
            {
                if (card && card.gameObject.activeSelf && target && target.healthComponent &&
                    target.healthComponent.alive && target.teamComponent &&
                    TeamMask.GetEnemyTeams(Hud.targetMaster.teamIndex).HasTeam(target.teamComponent.teamIndex))
                {
                    if (aimLostAt < 0f) aimLostAt = now;
                    if (now - aimLostAt < Plugin.Instance.EnemyAimLinger.Value) return;
                }
                Clear();
                return;
            }

            aimLostAt = -1f;
            if (candidate != target)
            {
                Hide();
                target = candidate;
                showAfter = now + 0.2f;
            }
            if (!target || now < showAfter) return;

            if (!card)
            {
                var instance = Instantiate(Prefab, transform, false);
                if (!instance.TryGetComponent(out card))
                {
                    Destroy(instance);
                    return;
                }

                card.gameObject.AddComponent<EnemyCardPosition>();
                card.OverrideIconColor(Color.white);
            }

            if (!card.gameObject.activeSelf || description == null)
            {
                card.gameObject.SetActive(true);
                card.OverrideTitle(target.GetDisplayName());
                if (card.asyncIconImage) card.asyncIconImage.SetValue(target.portraitIcon);
                card.SetNotificationT(0f);
                nextRefresh = 0f;
            }

            if (now < nextRefresh) return;
            nextRefresh = now + 0.5f;
            string text = EnemyPingModule.Describe(target);
            if (text == description) return;
            description = text;
            card.OverrideDescription(text);
        }

        private static CharacterBody FindTarget(CameraRigController camera, CameraState state, TeamMask enemies)
        {
            var direct = TraceEnemy(camera.target, state.position, state.rotation * Vector3.forward, enemies, out _);
            float tolerance = Plugin.Instance.EnemyAimTolerance.Value;
            if (direct || !(tolerance > 0f)) return direct;

            // Check the inner ring first so a closer match to the crosshair wins.
            const int samples = 8;
            for (int ring = 1; ring <= 2; ring++)
            {
                float radius = Mathf.Tan(tolerance * (ring * 0.5f) * Mathf.Deg2Rad);
                float closest = float.PositiveInfinity;
                CharacterBody best = null;
                for (int i = 0; i < samples; i++)
                {
                    float angle = i * (2f * Mathf.PI / samples);
                    var offset = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 1f);
                    var body = TraceEnemy(camera.target, state.position, state.rotation * offset.normalized, enemies, out float distance);
                    if (!body || distance >= closest) continue;
                    closest = distance;
                    best = body;
                }
                if (best) return best;
            }
            return null;
        }

        private static CharacterBody TraceEnemy(GameObject source, Vector3 origin, Vector3 direction, TeamMask enemies, out float distance)
        {
            distance = 0f;
            int mask = LayerIndex.world.mask | LayerIndex.entityPrecise.mask;
            if (!Util.CharacterRaycast(source, new Ray(origin, direction), out var hit, 180f, mask, QueryTriggerInteraction.Collide) ||
                !hit.collider.TryGetComponent<HurtBox>(out var hurtBox) || !hurtBox.healthComponent || !hurtBox.healthComponent.alive)
                return null;

            distance = hit.distance;
            var body = hurtBox.healthComponent.body;
            return body && body.teamComponent && enemies.HasTeam(body.teamComponent.teamIndex) ? body : null;
        }
        internal void Clear()
        {
            target = null;
            aimLostAt = -1f;
            Hide();
        }

        private void Hide()
        {
            description = null;
            if (card && card.gameObject.activeSelf)
                card.gameObject.SetActive(false);
        }

        private void OnDisable() => Clear();

        private void OnDestroy()
        {
            if (card) Destroy(card.gameObject);
        }
    }
}