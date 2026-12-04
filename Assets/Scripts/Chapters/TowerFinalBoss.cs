using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    /// <summary>
    /// Jefe final de la parte alta de la torre.
    /// Tiene 3 puntos de vida visibles en una barra superior y es derrotado
    /// al recibir 3 pulsos de contrafrecuencia del M-80 (tecla C).
    /// </summary>
    [DefaultExecutionOrder(265)]
    public sealed class TowerFinalBoss : MonoBehaviour
    {
        public const int MaxHealth = 3;

        [SerializeField] private float patrolSpeed = 1.25f, chaseSpeed = 2.25f;
        [SerializeField] private float attackRange = 1.25f, attackCooldown = 2.3f;
        [SerializeField] private float scaleHeight = 1.55f;

        private SurvivalPlayer leo;
        private TowerClimbController climber;
        private FlashlightController flashlight;
        private SpriteRenderer art;
        private Light2D aura;

        private Sprite[] walkFrames, chaseFrames, attackFrames, hurtFrames;
        private int bossDeck;
        private int patrolDir = -1;
        private float animTime, hurtUntil, attackUntil, nextAttackAt, deathProgress;
        private bool wasDead, isAttacking;
        private float hudAlpha;
        private bool engaged;

        private GUIStyle titleStyle, hintStyle;

        public int Health { get; private set; } = MaxHealth;
        public bool Defeated { get; private set; }
        public bool EncounterActive => gameObject.scene.name=="N4_TorreSuperior"&&leo!=null&&climber!=null&&!Defeated&&!leo.Dead&&!leo.Cinematic&&leo.CanAct&&!climber.IsClimbing&&climber.CurrentDeck==bossDeck;
        public bool HudVisible => engaged&&hudAlpha>.01f&&leo!=null&&!leo.Dead&&!leo.Cinematic&&!GameplayPause.IsPaused&&HudVisibility.IsVisible;

        public void Configure(SurvivalPlayer player, TowerClimbController towerClimber, Material material)
        {
            leo = player;
            climber = towerClimber;
            flashlight = player != null ? player.GetComponentInChildren<FlashlightController>() : null;
            bossDeck = climber != null ? Mathf.Max(0, climber.DeckCount - 1) : 0;

            LoadSprites();

            art = GetComponent<SpriteRenderer>() ?? gameObject.AddComponent<SpriteRenderer>();
            if (material != null) art.sharedMaterial = material;
            if (walkFrames.Length > 0) art.sprite = walkFrames[0];

            if (art.sprite != null && art.sprite.bounds.size.y > 0.01f)
            {
                float s = scaleHeight / art.sprite.bounds.size.y;
                transform.localScale = new Vector3(s, s, 1f);
            }

            var lightObj = new GameObject("Aura del Jefe Final", typeof(Light2D));
            lightObj.transform.SetParent(transform, false);
            lightObj.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            aura = lightObj.GetComponent<Light2D>();
            aura.lightType = Light2D.LightType.Point;
            aura.color = new Color(0.92f, 0.16f, 0.22f);
            aura.intensity = 0.75f;
            aura.pointLightOuterRadius = 2.6f;
            aura.pointLightInnerRadius = 0.15f;

            ResetBoss();
        }

        private void LoadSprites()
        {
            walkFrames = LoadRow("walk", 5);
            chaseFrames = LoadRow("chase", 4);
            attackFrames = LoadRow("attack", 2);
            hurtFrames = LoadRow("hurt", 3);
        }

        private static Sprite[] LoadRow(string prefix, int maxCount)
        {
            var list = new List<Sprite>();
            for (int i = 0; i < maxCount; i++)
            {
                var tex = Resources.Load<Texture2D>($"JefeTorre/{prefix}_{i}");
                if (tex == null) break;
                tex.filterMode = FilterMode.Point;
                var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.03f), 100f);
                list.Add(sp);
            }
            return list.ToArray();
        }

        private void ResetBoss()
        {
            if(LateChapters.Progress.Finale.DeepDefeated)
            {Health=0;Defeated=true;deathProgress=1;if(art!=null)art.enabled=false;if(aura!=null)aura.enabled=false;return;}
            Health = MaxHealth;
            Defeated = false;
            deathProgress = 0f;
            hurtUntil = 0f;
            attackUntil = 0f;
            isAttacking = false;
            if (climber != null && climber.DeckCount > 0)
            {
                var deck = climber.GetDeck(bossDeck);
                transform.position = new Vector3(deck.maxX - 0.8f, deck.y, 0f);
            }
            if (art != null) { art.enabled = true; art.color = Color.white; }
            if (aura != null) { aura.enabled = true; aura.intensity = 0.75f; }
        }

        private void Update()
        {
            if (GameplayPause.InputsBlocked || leo == null || climber == null || climber.DeckCount == 0) return;
            if(gameObject.scene.name!="N4_TorreSuperior")return;
            if(EncounterActive)engaged=true;
            hudAlpha=Mathf.MoveTowards(hudAlpha,EncounterActive?1:0,Time.deltaTime*.8f);

            if (leo.Dead) { wasDead = true; return; }
            if (wasDead) { wasDead = false; ResetBoss(); return; }

            if (Defeated)
            {
                UpdateAnimation(hurtFrames,4f,loop:false);
                deathProgress = Mathf.MoveTowards(deathProgress, 1f, Time.deltaTime * 0.85f);
                if (art != null)
                {
                    art.color = new Color(0.75f, 0.2f, 0.25f, 1f - deathProgress);
                    if (deathProgress >= 1f) art.enabled = false;
                }
                if (aura != null)
                {
                    aura.intensity = 0.75f * (1f - deathProgress);
                    if (deathProgress >= 1f) aura.enabled = false;
                }
                return;
            }

            if (flashlight == null) flashlight = leo.GetComponentInChildren<FlashlightController>();

            var deck = climber.GetDeck(bossDeck);
            float minX = deck.minX + 0.55f, maxX = deck.maxX - 0.55f;
            bool sameDeck = !climber.IsClimbing && climber.CurrentDeck == bossDeck;
            bool hurting = Time.time < hurtUntil;

            if (hurting)
            {
                UpdateAnimation(hurtFrames, 7f, loop: false);
                art.color = Color.Lerp(Color.white, new Color(1f, 0.35f, 0.35f), Mathf.PingPong(Time.time * 12f, 1f));
                return;
            }

            art.color = Color.white;

            if (isAttacking)
            {
                UpdateAnimation(attackFrames, 8f, loop: false);
                if (Time.time >= attackUntil) isAttacking = false;
                return;
            }

            bool slowedByLight = leo.CanAct && !leo.Cinematic && flashlight != null &&
                flashlight.IsIlluminating(transform.position + new Vector3(0f, 0.6f, 0f), leo.transform, transform, 15f, true);

            float x = transform.position.x;
            if (sameDeck && leo.CanAct && !leo.Cinematic)
            {
                float targetX = Mathf.Clamp(leo.transform.position.x, minX, maxX);
                float dist = Mathf.Abs(targetX - x);
                art.flipX = targetX < x;

                if (dist <= attackRange && Time.time >= nextAttackAt)
                {
                    isAttacking = true;
                    attackUntil = Time.time + 0.42f;
                    nextAttackAt = Time.time + attackCooldown;
                    animTime = 0f;
                    leo.TakeDamage(1);
                    return;
                }

                float speed = chaseSpeed * (slowedByLight ? 0.7f : 1f);
                x = Mathf.MoveTowards(x, targetX, speed * Time.deltaTime);
                UpdateAnimation(chaseFrames, 9f, loop: true);
            }
            else
            {
                x += patrolDir * patrolSpeed * Time.deltaTime;
                if (x >= maxX) { x = maxX; patrolDir = -1; }
                else if (x <= minX) { x = minX; patrolDir = 1; }
                art.flipX = patrolDir < 0;
                UpdateAnimation(walkFrames, 6f, loop: true);
            }

            transform.position = new Vector3(x, deck.y, 0f);
            art.sortingOrder = Mathf.RoundToInt(-deck.y * 32f) - 1;
        }

        private void UpdateAnimation(Sprite[] frames, float fps, bool loop)
        {
            if (art == null || frames == null || frames.Length == 0) return;
            animTime += Time.deltaTime;
            int idx = loop
                ? Mathf.FloorToInt(animTime * fps) % frames.Length
                : Mathf.Min(frames.Length - 1, Mathf.FloorToInt(animTime * fps));
            art.sprite = frames[idx];
        }

        public bool ReceiveCounterfrequency(Vector2 origin, float radius)
        {
            if (!EncounterActive || Time.time < hurtUntil) return false;
            if (Vector2.Distance(origin, transform.position) > Mathf.Max(radius, 5.2f)) return false;

            Health = Mathf.Max(0, Health - 1);
            animTime = 0f;

            if (Health <= 0)
            {
                Defeated = true;
                LateChapters.Progress.Finale.MarkDeepDefeated();
                SurvivalPlayer.Notify("Deep ha sido derrotado.");
                return true;
            }

            hurtUntil = Time.time + 1.05f;
            float pushDir = Mathf.Sign(transform.position.x - origin.x);
            if (pushDir == 0f) pushDir = 1f;
            if (climber != null && climber.DeckCount > 0)
            {
                var deck = climber.GetDeck(bossDeck);
                float pushedX = Mathf.Clamp(transform.position.x + pushDir * 1.4f, deck.minX + 0.55f, deck.maxX - 0.55f);
                transform.position = new Vector3(pushedX, deck.y, 0f);
            }
            SurvivalPlayer.Notify($"¡Impacto del M-80! ({Health}/{MaxHealth} restante)");
            return true;
        }

        private void OnGUI()
        {
            if (!HudVisible)
                return;

            if (titleStyle == null)
            {
                titleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                titleStyle.normal.textColor = new Color(0.95f, 0.88f, 0.86f);
                hintStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 10,
                    alignment = TextAnchor.MiddleCenter
                };
                hintStyle.normal.textColor = new Color(0.75f, 0.82f, 0.8f);
            }

            var oldMatrix = GUI.matrix;
            var oldColor = GUI.color;
            int oldDepth = GUI.depth;
            float scale = HudLayout.Scale;
            float screenW = Screen.width / scale;
            GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
            GUI.depth = -25;

            try
            {
                float barW = 280f;
                float x = (screenW - barW) * 0.5f;
                float y = 16f;

                DrawRect(new Rect(x - 10f, y - 4f, barW + 20f, 52f), new Color(0.03f, 0.04f, 0.05f, 0.88f));
                DrawRect(new Rect(x - 10f, y - 4f, barW + 20f, 1.5f), new Color(0.75f, 0.2f, 0.25f, 0.9f));

                GUI.color = new Color(1,1,1,hudAlpha);
                GUI.Label(new Rect(x, y - 2f, barW, 18f), "Deep", titleStyle);

                float segGap = 6f;
                float segW = (barW - segGap * (MaxHealth - 1)) / MaxHealth;
                for (int i = 0; i < MaxHealth; i++)
                {
                    Rect seg = new Rect(x + i * (segW + segGap), y + 18f, segW, 11f);
                    DrawRect(seg, new Color(0.16f, 0.09f, 0.11f, 0.95f));
                    if (i < Health)
                        DrawRect(new Rect(seg.x + 1f, seg.y + 1f, seg.width - 2f, seg.height - 2f), new Color(0.86f, 0.19f, 0.24f, 1f));
                }

                GUI.color = Color.white;
                GUI.color=new Color(1,1,1,hudAlpha);
                GUI.Label(new Rect(x, y + 31f, barW, 16f), $"Pulso M-80 [C] para derrotarlo ({Health}/{MaxHealth})", hintStyle);
            }
            finally
            {
                GUI.matrix = oldMatrix;
                GUI.color = oldColor;
                GUI.depth = oldDepth;
            }
        }

        private void DrawRect(Rect area, Color color)
        {
            GUI.color = color;
            GUI.color=new Color(color.r,color.g,color.b,color.a*hudAlpha);
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        private void OnDestroy()
        {
            foreach(var frames in new[]{walkFrames,chaseFrames,attackFrames,hurtFrames})if(frames!=null)foreach(var sprite in frames)if(sprite!=null)Destroy(sprite);
        }
    }
}
