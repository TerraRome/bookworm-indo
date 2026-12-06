using System.Collections;
using UnityEngine;

// Code-driven cut-out animation for the tuyul: idle (breathe, ears, arms, blink), Hit() and Attack().
public class TuyulRig : MonoBehaviour
{
    public float speed = 1f;
    public Color baseTint = Color.white;
    Transform body, head, earL, earR, armL, armR, eyeL, eyeR;
    SpriteRenderer[] renderers;
    Vector3 basePos;
    float nextBlink, blinkT = -1f, hitT = -1f, attackT = -1f;

    void Awake()
    {
        body = Find("body"); head = Find("head"); earL = Find("ear_L"); earR = Find("ear_R");
        armL = Find("arm_L"); armR = Find("arm_R"); eyeL = Find("eye_L"); eyeR = Find("eye_R");
        renderers = GetComponentsInChildren<SpriteRenderer>();
        basePos = transform.localPosition;
        nextBlink = Time.time + Random.Range(1.5f, 4f);
    }

    public void SetBaseTint(Color tint)
    {
        baseTint = tint;
        if (renderers != null) foreach (var r in renderers) r.color = baseTint;
    }

    public void SetBasePosition(Vector3 pos)
    {
        basePos = pos;
        transform.localPosition = pos;
    }

    public void ResetPose()
    {
        hitT = -1f;
        attackT = -1f;
        transform.localPosition = basePos;
        if (renderers != null) foreach (var r in renderers) r.color = baseTint;
    }

    Transform Find(string n)
    {
        foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == n) return t;
        return null;
    }

    [ContextMenu("Hit")] public void Hit() { hitT = 0f; }
    [ContextMenu("Attack")] public void Attack() { attackT = 0f; }

    void Update()
    {
        float t = Time.time * speed;
        float breath = Mathf.Sin(t * 4f);

        // idle: squash-and-stretch breath, head bob, ear and arm wiggle
        body.localScale = new Vector3(1f + breath * 0.025f, 1f - breath * 0.035f, 1f);
        head.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 2f) * 4f);
        earL.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 5f) * 8f);
        earR.localRotation = Quaternion.Euler(0, 0, -Mathf.Sin(t * 5f + 0.6f) * 8f);
        if (armL) armL.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 4f) * 10f); // TuyulAI has no arms: hands hug the tile on the body
        if (armR) armR.localRotation = Quaternion.Euler(0, 0, -Mathf.Sin(t * 4f) * 10f);

        // blink
        if (blinkT < 0f && Time.time >= nextBlink) blinkT = 0f;
        float eyeY = 1f;
        if (blinkT >= 0f)
        {
            blinkT += Time.deltaTime;
            eyeY = Mathf.Clamp01(Mathf.Abs(blinkT - 0.07f) / 0.07f);
            if (blinkT > 0.14f) { blinkT = -1f; nextBlink = Time.time + Random.Range(2f, 4.5f); }
        }
        eyeL.localScale = eyeR.localScale = new Vector3(1f, Mathf.Max(0.1f, eyeY), 1f);

        Vector3 offset = Vector3.zero;
        Color tint = baseTint;

        // hit: shake, squash, flash (0.35 s)
        if (hitT >= 0f)
        {
            hitT += Time.deltaTime;
            float k = Mathf.Clamp01(1f - hitT / 0.35f);
            offset.x = Mathf.Sin(hitT * 70f) * 0.15f * k;
            body.localScale = new Vector3(1f + 0.15f * k, 1f - 0.15f * k, 1f);
            Color flashTarget = baseTint == Color.white ? new Color(1f, 0.7f, 0.7f) : Color.white;
            tint = Color.Lerp(baseTint, flashTarget, k);
            if (hitT > 0.35f) hitT = -1f;
        }

        // attack: wind up back, then dash toward the hero (left) and return (0.5 s)
        if (attackT >= 0f)
        {
            attackT += Time.deltaTime;
            float a = attackT / 0.5f;
            offset.x += a < 0.3f ? Mathf.Lerp(0f, 0.3f, a / 0.3f) : -Mathf.Sin((a - 0.3f) / 0.7f * Mathf.PI) * 1.2f;
            if (attackT > 0.5f) attackT = -1f;
        }

        transform.localPosition = basePos + offset;
        foreach (var r in renderers) r.color = tint;
    }
}
