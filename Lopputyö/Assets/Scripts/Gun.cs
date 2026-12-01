using System.Collections;
using UnityEngine;

// Left click = shoot (hold if Automatic is ticked), R = reload.
// Animates itself with code (recoil + reload), or can use your own Animator instead.
public class Gun : Item
{
    [Header("Shooting")]
    public float damage = 20f;
    public float range = 100f;
    public float fireRate = 0.15f;      // seconds between shots
    public bool automatic = false;      // hold click to keep firing

    [Header("Ammo")]
    public int magazineSize = 12;
    public int reserveAmmo = 48;
    public bool infiniteReserve = false;
    public bool autoReloadWhenEmpty = true;
    public float reloadTime = 0f;       // 0 = automatic (1.6s, or your clip's length if not using code animation)

    [Header("Code Animation")]
    public bool proceduralAnimation = true;   // animates the gun with code. Turns your Animator off.

    [Header("Recoil")]
    public Vector3 recoilKick = new Vector3(0f, 0.01f, -0.07f);   // how far back the gun jumps per shot
    public Vector3 recoilTilt = new Vector3(-5f, 1.5f, 1f);       // pitch up, random yaw, random roll per shot
    public float recoilSnap = 40f;      // how fast it kicks
    public float recoilReturn = 12f;    // how fast it settles back
    public float maxRecoil = 2.5f;      // limits stacking during automatic fire

    [Header("Reload Animation")]
    public Vector3 reloadPosition = new Vector3(0.04f, -0.16f, -0.03f);   // where the gun drops to
    public Vector3 reloadRotation = new Vector3(22f, 8f, -30f);           // how it tilts (x = muzzle down, z = roll)

    [Header("Your Own Animator (only if Code Animation is off)")]
    public Animator animator;           // leave empty to find it on the gun automatically
    public bool useTriggers = true;     // true = Animator triggers, false = play states by name
    public string shootAnim = "Shoot";
    public string reloadAnim = "Reload";

    [Header("Effects (optional)")]
    public ParticleSystem muzzleFlash;
    public AudioSource audioSource;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    public AudioClip emptySound;

    [Header("Debug")]
    public bool debugHits = true;       // prints what each shot hit in the Console

    int ammo;
    bool reloading;
    bool held;
    float nextShotTime;

    // animation state
    Vector3 recoilTargetPos, recoilCurPos;
    Vector3 recoilTargetRot, recoilCurRot;
    Vector3 reloadPosOffset, reloadRotOffset;

    public int Ammo { get { return ammo; } }

    protected override void Awake()
    {
        base.Awake();
        ammo = magazineSize;

        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        // An Animator would fight the code animation, so switch it off
        if (proceduralAnimation && animator != null) animator.enabled = false;
    }

    public override void OnEquipped(Transform hand)
    {
        base.OnEquipped(hand);
        held = true;
        reloading = false;
        ResetAnimation();
    }

    public override void OnUnequipped()
    {
        held = false;
        base.OnUnequipped();
    }

    public override void OnDropped(Vector3 position, Vector3 force)
    {
        held = false;
        reloading = false;
        ResetAnimation();
        base.OnDropped(position, force);
    }

    // PlayerHand calls this on left click. The gun reads its own input
    // (so it can support holding the button), so this does nothing.
    public override void Use() { }

    void Update()
    {
        if (!held || reloading) return;

        // Empty: reload by itself
        if (ammo <= 0 && autoReloadWhenEmpty && Time.time >= nextShotTime)
        {
            TryReload();
            return;
        }

        bool fire = automatic ? Input.GetMouseButton(0) : Input.GetMouseButtonDown(0);
        if (fire) TryShoot();

        if (Input.GetKeyDown(KeyCode.R)) TryReload();
    }

    // Applies the animation on top of where the gun is held
    void LateUpdate()
    {
        if (!held || !proceduralAnimation) return;

        float dt = Time.deltaTime;

        // The kick decays back to zero, and the gun chases the kick
        recoilTargetPos = Vector3.Lerp(recoilTargetPos, Vector3.zero, recoilReturn * dt);
        recoilTargetRot = Vector3.Lerp(recoilTargetRot, Vector3.zero, recoilReturn * dt);
        recoilCurPos = Vector3.Lerp(recoilCurPos, recoilTargetPos, recoilSnap * dt);
        recoilCurRot = Vector3.Lerp(recoilCurRot, recoilTargetRot, recoilSnap * dt);

        transform.localPosition = heldPosition + recoilCurPos + reloadPosOffset;
        transform.localRotation = Quaternion.Euler(recoilCurRot + reloadRotOffset) * Quaternion.Euler(heldRotation);
    }

    void ResetAnimation()
    {
        recoilTargetPos = recoilCurPos = Vector3.zero;
        recoilTargetRot = recoilCurRot = Vector3.zero;
        reloadPosOffset = reloadRotOffset = Vector3.zero;
    }

    // ---------- Shooting ----------

    void TryShoot()
    {
        if (Time.time < nextShotTime) return;

        if (ammo <= 0)
        {
            if (Input.GetMouseButtonDown(0)) PlaySound(emptySound);
            return;
        }

        nextShotTime = Time.time + fireRate;
        ammo--;

        AddRecoil();
        PlayAnim(shootAnim);
        if (muzzleFlash != null) muzzleFlash.Play();
        PlaySound(shootSound);

        FireRay();
    }

    void AddRecoil()
    {
        if (!proceduralAnimation) return;

        recoilTargetPos += recoilKick;
        recoilTargetRot += new Vector3(
            recoilTilt.x,
            Random.Range(-recoilTilt.y, recoilTilt.y),
            Random.Range(-recoilTilt.z, recoilTilt.z));

        // Don't let automatic fire stack up forever
        recoilTargetPos = Vector3.ClampMagnitude(recoilTargetPos, recoilKick.magnitude * maxRecoil);
        recoilTargetRot = Vector3.ClampMagnitude(recoilTargetRot, recoilTilt.magnitude * maxRecoil);
    }

    void FireRay()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("Gun: no camera tagged MainCamera found.");
            return;
        }

        // Shoots from the middle of the screen
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (!Physics.Raycast(ray, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            if (debugHits) Debug.Log("Gun: shot hit nothing.");
            return;
        }

        Debug.DrawLine(ray.origin, hit.point, Color.red, 0.3f);

        IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
        if (target != null)
        {
            target.TakeDamage(damage);
            if (debugHits) Debug.Log("Gun: hit " + hit.collider.name + " for " + damage + " damage.");
        }
        else if (debugHits)
        {
            Debug.Log("Gun: hit " + hit.collider.name + " but it has no IDamageable script (add one to your enemy).");
        }
    }

    // ---------- Reloading ----------

    void TryReload()
    {
        if (reloading) return;
        if (ammo >= magazineSize) return;
        if (!infiniteReserve && reserveAmmo <= 0) return;

        StartCoroutine(Reload());
    }

    IEnumerator Reload()
    {
        reloading = true;
        PlayAnim(reloadAnim);
        PlaySound(reloadSound);

        float time = reloadTime;
        if (time <= 0f) time = proceduralAnimation ? 1.6f : ClipLength(reloadAnim);
        if (time <= 0f) time = 1.5f;

        if (proceduralAnimation) yield return ReloadMotion(time);
        else yield return new WaitForSeconds(time);

        int needed = magazineSize - ammo;
        int taken = infiniteReserve ? needed : Mathf.Min(needed, reserveAmmo);
        ammo += taken;
        if (!infiniteReserve) reserveAmmo -= taken;

        reloading = false;
    }

    struct ReloadKey
    {
        public Vector3 pos, rot;
        public float fraction;   // share of the total reload time

        public ReloadKey(Vector3 pos, Vector3 rot, float fraction)
        {
            this.pos = pos;
            this.rot = rot;
            this.fraction = fraction;
        }
    }

    // Lower and tilt the gun, drop the mag, swap it, slam it in, rack the slide, come back up
    IEnumerator ReloadMotion(float total)
    {
        Vector3 lp = reloadPosition;
        Vector3 lr = reloadRotation;

        ReloadKey[] keys = new ReloadKey[]
        {
            new ReloadKey(lp,                                   lr,                                  0.25f), // lower and tilt
            new ReloadKey(lp + new Vector3(0f, -0.04f, 0f),     lr + new Vector3(3f, 0f, -2f),       0.08f), // old mag drops out
            new ReloadKey(lp + new Vector3(0f, 0.02f, 0f),      lr + new Vector3(-2f, 0f, 1f),       0.30f), // swapping mags
            new ReloadKey(lp + new Vector3(0f, 0.04f, 0f),      lr + new Vector3(-5f, 0f, 2f),       0.08f), // new mag slams in
            new ReloadKey(new Vector3(0.02f, -0.05f, -0.08f),   new Vector3(8f, 3f, -10f),           0.12f), // rack the slide
            new ReloadKey(Vector3.zero,                         Vector3.zero,                        0.17f)  // back to aiming
        };

        Vector3 fromPos = Vector3.zero;
        Vector3 fromRot = Vector3.zero;

        foreach (ReloadKey key in keys)
        {
            float duration = total * key.fraction;

            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                float e = k * k * (3f - 2f * k);
                reloadPosOffset = Vector3.Lerp(fromPos, key.pos, e);
                reloadRotOffset = Vector3.Lerp(fromRot, key.rot, e);
                yield return null;
            }

            reloadPosOffset = key.pos;
            reloadRotOffset = key.rot;
            fromPos = key.pos;
            fromRot = key.rot;
        }

        reloadPosOffset = Vector3.zero;
        reloadRotOffset = Vector3.zero;
    }

    // ---------- Animator / sound helpers (only used when Code Animation is off) ----------

    void PlayAnim(string name)
    {
        if (proceduralAnimation) return;
        if (animator == null || string.IsNullOrEmpty(name)) return;

        if (useTriggers)
        {
            if (!HasTrigger(name))
            {
                Debug.LogWarning("Gun: the Animator has no trigger parameter called '" + name + "'. Add one, or untick Use Triggers.");
                return;
            }
            animator.ResetTrigger(name);
            animator.SetTrigger(name);
        }
        else
        {
            animator.Play(name, 0, 0f);
        }
    }

    bool HasTrigger(string name)
    {
        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.name == name && p.type == AnimatorControllerParameterType.Trigger) return true;
        }
        return false;
    }

    float ClipLength(string name)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return 0f;

        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name.ToLower().Contains(name.ToLower())) return clip.length;
        }
        return 0f;
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
    }
}