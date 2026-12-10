using UnityEngine;

[RequireComponent(typeof(Unit))]
public class UnitVisual : MonoBehaviour {
    public Transform body;
    public Animator animator;
    public float bobHeight = 0.02f;
    public float bobSpeed = 12f;
    public bool spriteFacesRight = true;
    public Color hitColor = new Color(1f, 0.3f, 0.3f);

    [Header("Attack Motion")]
    public float lungeDistance = 0.2f;
    public float punchScale = 0.2f;
    public bool flipBodyScaleX = false;
    public float attackLockDuration = 0.45f;

    [Header("Animator States & Triggers")]
    public string idleStateName = "Idle";
    public string moveTriggerName = "MoveTrig";
    public string moveStateName = "Move";
    public float moveRestartInterval = 0f;
    public float stopGraceTime = 0.12f;
    public string attackStateName = "Attack";
    public string attackTriggerName = "AttackTrig";
    public float crossFadeDuration = 0.05f;
    public bool disableAnimationEvents = true;

    [Header("Spawn Audio")]
    public AudioClip spawnSound;
    [Range(0f, 1f)] public float spawnVolume = 0.7f;
    [Range(0f, 0.3f)] public float spawnPitchVariation = 0.08f;

    [Header("Attack Audio")]
    public AudioClip attackSound;
    [Range(0f, 1f)] public float attackVolume = 0.8f;
    [Range(0f, 0.3f)] public float pitchVariation = 0.08f;

    Unit unit;
    UnitCombat combat;
    SpriteRenderer sr;
    AudioSource audioSource;
    Vector3 lastPos, bodyBasePos, bodyBaseScale, lungeDir;
    float attackT = 1f, flash, lastHp, moveTimer, attackLockTimer, stillTimer;
    bool wasMoving;

    void Awake() {
        unit = GetComponent<Unit>();
        combat = GetComponent<UnitCombat>();
        sr = GetComponentInChildren<SpriteRenderer>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null && disableAnimationEvents) animator.fireEvents = false;
        if (body == null && sr != null) body = sr.transform;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }
    }

    void Start() {
        lastPos = transform.position;
        lastHp = unit.Hp;
        if (body != null) {
            bodyBasePos = body.localPosition;
            bodyBaseScale = body.localScale;
        }
        if (combat != null) combat.OnAttack += OnAttack;

        PlaySpawnSound();
    }

    void OnDestroy() {
        if (combat != null) combat.OnAttack -= OnAttack;
    }

    string ResolveState(string primary, params string[] fallbacks) {
        if (animator == null || animator.runtimeAnimatorController == null) return primary;
        if (!string.IsNullOrEmpty(primary) && animator.HasState(0, Animator.StringToHash(primary))) {
            return primary;
        }
        if (fallbacks != null) {
            foreach (string fb in fallbacks) {
                if (!string.IsNullOrEmpty(fb) && animator.HasState(0, Animator.StringToHash(fb))) {
                    return fb;
                }
            }
        }
        return primary;
    }

    void TrySetTrigger(string triggerName) {
        if (animator == null || animator.runtimeAnimatorController == null || string.IsNullOrEmpty(triggerName)) return;
        foreach (var p in animator.parameters) {
            if (p.name == triggerName && p.type == AnimatorControllerParameterType.Trigger) {
                animator.SetTrigger(triggerName);
                break;
            }
        }
    }

    void PlaySpawnSound() {
        if (spawnSound == null || audioSource == null) return;
        audioSource.pitch = 1f + Random.Range(-spawnPitchVariation, spawnPitchVariation);
        audioSource.PlayOneShot(spawnSound, spawnVolume);
    }

    void PlayAttackSound() {
        if (attackSound == null || audioSource == null) return;
        audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        audioSource.PlayOneShot(attackSound, attackVolume);
    }

    void OnAttack(Damageable target) {
        attackT = 0f;
        moveTimer = 0f;
        attackLockTimer = attackLockDuration;

        PlayAttackSound();

        if (target != null) {
            Vector3 d = target.transform.position - transform.position;
            d.z = 0f;
            lungeDir = d.sqrMagnitude > 0.0001f ? d.normalized : Vector3.zero;
        } else {
            lungeDir = Vector3.zero;
        }

        if (animator != null && animator.runtimeAnimatorController != null) {
            if (disableAnimationEvents) animator.fireEvents = false;

            TrySetTrigger(attackTriggerName);

            string activeAttackState = ResolveState(attackStateName, "AttackGolem", "Attack");
            int stateHash = Animator.StringToHash(activeAttackState);
            if (!string.IsNullOrEmpty(activeAttackState) && animator.HasState(0, stateHash)) {
                animator.CrossFadeInFixedTime(stateHash, crossFadeDuration, 0, 0f);
            }
        }
    }

    void Update() {
        if (body == null || unit == null || unit.Data == null) return;

        if (attackLockTimer > 0f) {
            attackLockTimer -= Time.deltaTime;
        }

        Vector3 delta = transform.position - lastPos;
        lastPos = transform.position;

        float speed = Time.deltaTime > 0f ? delta.magnitude / Time.deltaTime : 0f;
        if (speed > 0.05f) {
            stillTimer = 0f;
        } else {
            stillTimer += Time.deltaTime;
        }
        bool moving = stillTimer < stopGraceTime;

        float dx = combat != null && combat.Target != null
            ? combat.Target.transform.position.x - transform.position.x
            : delta.x;

        if (Mathf.Abs(dx) > 0.01f) {
            bool faceLeft = (dx < 0f) == spriteFacesRight;
            if (sr != null) sr.flipX = faceLeft;
            if (flipBodyScaleX) {
                float signX = faceLeft ? -1f : 1f;
                bodyBaseScale.x = Mathf.Abs(bodyBaseScale.x) * signX;
            }
        }

        if (animator != null && animator.runtimeAnimatorController != null && unit.Hp > 0f && attackLockTimer <= 0f) {
            string activeAttackState = ResolveState(attackStateName, "AttackGolem", "Attack");
            string activeMoveState = ResolveState(moveStateName, "MoveGolem", "Move");
            string activeIdleState = ResolveState(idleStateName, "IdleGolem", "Idle");

            AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);
            bool isAttacking = !string.IsNullOrEmpty(activeAttackState) && currentState.IsName(activeAttackState);

            if (!isAttacking) {
                string desiredState = moving ? activeMoveState : activeIdleState;
                int desiredHash = Animator.StringToHash(desiredState);

                if (moving) {
                    if (!wasMoving) {
                        moveTimer = 0f;
                        TrySetTrigger(moveTriggerName);
                        if (!string.IsNullOrEmpty(desiredState) && animator.HasState(0, desiredHash)) {
                            animator.CrossFadeInFixedTime(desiredHash, 0.05f, 0, 0f);
                        }
                    } else if (moveRestartInterval > 0f) {
                        moveTimer += Time.deltaTime;
                        if (moveTimer >= moveRestartInterval) {
                            moveTimer = 0f;
                            if (!string.IsNullOrEmpty(desiredState) && animator.HasState(0, desiredHash)) {
                                animator.CrossFadeInFixedTime(desiredHash, 0.04f, 0, 0f);
                            }
                        }
                    }
                } else {
                    moveTimer = 0f;
                    if (!string.IsNullOrEmpty(desiredState) && animator.HasState(0, desiredHash) && !currentState.IsName(desiredState)) {
                        animator.CrossFadeInFixedTime(desiredHash, 0.08f, 0);
                    }
                }
            }
        }
        wasMoving = moving;

        float bob = (moving || unit.Data.isFlying)
            ? Mathf.Abs(Mathf.Sin(Time.time * bobSpeed)) * bobHeight
            : 0f;

        attackT += Time.deltaTime / 0.2f;
        float punch = attackT < 1f ? Mathf.Sin(attackT * Mathf.PI) : 0f;

        body.localPosition = bodyBasePos + Vector3.up * bob + lungeDir * (lungeDistance * punch);
        body.localScale = bodyBaseScale * (1f + punchScale * punch);

        if (unit.Hp < lastHp) flash = 0.12f;
        lastHp = unit.Hp;
        flash -= Time.deltaTime;
        if (sr != null) sr.color = flash > 0f ? hitColor : Color.white;
    }
}