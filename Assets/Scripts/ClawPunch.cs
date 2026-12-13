using System.Collections;
using UnityEngine;

// Büyük robot kırma vuruşunda pençeli kolu (RobotAnimator'un üzerine yazarak) kısa süre öne savurur.
[DefaultExecutionOrder(200)]
public class ClawPunch : MonoBehaviour
{
    const float Duration = 0.25f, MaxAngle = 70f, MaxPush = 0.15f;

    RobotAnimator anim; RobotSkin skin;
    Transform frontArm, backArm, rageArm, lastArm;
    Vector3 frontRest, backRest, rageRest, lastRest;
    Quaternion lastBaseRot, rageBaseRot;
    Coroutine co;
    float weight;
    bool playing;

    public static void Play(Transform robot)
    {
        if (!robot) return;
        var p = robot.GetComponent<ClawPunch>(); if (!p) p = robot.gameObject.AddComponent<ClawPunch>();
        p.Trigger();
    }

    void Awake()
    {
        anim = GetComponent<RobotAnimator>();
        skin = GetComponent<RobotSkin>();
    }

    void EnsureArms()
    {
        if (frontArm || backArm || rageArm) return;
        // RobotSkin.rage sahne içi çocuksa ayrıca bulunur; prefab asset ise sprite değişimi ana kolda olur.
        var rageChild = skin && skin.rage && skin.rage.transform.IsChildOf(transform) ? skin.rage.transform : null;
        frontArm = FindArm(transform, rageChild, "Arm Front Pivot", "Claw Hand", "Arm Front");
        backArm = FindArm(transform, rageChild, "Arm Back Pivot", "Hack Panel", "Arm Back");
        if (frontArm) frontRest = frontArm.localPosition;
        if (backArm) backRest = backArm.localPosition;
        if (rageChild)
        {
            rageArm = FindArm(rageChild, null, "Arm Front Pivot", "Claw Hand", "Arm Front");
            if (rageArm) { rageRest = rageArm.localPosition; rageBaseRot = rageArm.localRotation; }
        }
    }

    static Transform FindArm(Transform root, Transform exclude, string pivot, string hand, string part)
    {
        Transform handT = null, partT = null;
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            if (exclude && t.IsChildOf(exclude)) continue;
            if (t.name == pivot) return t;
            if (t.name == hand) handT = t;
            else if (t.name == part) partT = t;
        }
        if (handT)
            for (var p = handT; p && p != root; p = p.parent)
                if (p.parent && (p.parent == root || p.parent.name == "Upper"))
                    return p.name == hand && partT ? partT : p;
        return partT ? partT : handT;
    }

    void Trigger()
    {
        EnsureArms();
        if (!frontArm && !backArm && !rageArm) return;
        if (co != null) StopCoroutine(co);
        co = StartCoroutine(Punch());
    }

    IEnumerator Punch()
    {
        playing = true;
        float t = 0.02f;
        weight = Eval(t / Duration);
        while (t < Duration)
        {
            yield return null;
            t += Time.deltaTime;
            weight = Eval(t / Duration);
        }
        weight = 0f;
        playing = false;
        Restore();
        co = null;
    }

    static float Eval(float u)
    {
        u = Mathf.Clamp01(u);
        return u < 0.35f ? Mathf.Sin((u / 0.35f) * Mathf.PI * 0.5f) : Mathf.SmoothStep(1f, 0f, (u - 0.35f) / 0.65f);
    }

    void LateUpdate()
    {
        if (!playing) return;
        // Sola normal bakışta RobotSkin pençe ile paneli yer değiştirir; öfke modunda pençe ön koldadır.
        bool swapped = skin && !skin.raging && skin.left && transform.localScale.x < 0 && backArm;
        var arm = swapped ? backArm : frontArm;
        if (arm)
        {
            if (lastArm != arm)
            {
                RestoreArm();
                lastArm = arm;
                lastRest = arm == backArm ? backRest : frontRest;
                lastBaseRot = arm.localRotation;
            }
            // localRotation / localPosition, robotun localScale.x işaretiyle otomatik olarak baktığı yöne aynalanır.
            var rot = Quaternion.Euler(0, 0, MaxAngle * weight);
            arm.localRotation = anim && anim.enabled ? arm.localRotation * rot : lastBaseRot * rot;
            arm.localPosition = lastRest + Vector3.right * (MaxPush * weight);
        }

        if (rageArm && skin && skin.raging)
        {
            var rot = Quaternion.Euler(0, 0, MaxAngle * weight);
            rageArm.localRotation = rageBaseRot * rot;
            rageArm.localPosition = rageRest + Vector3.right * (MaxPush * weight);
        }
    }

    void RestoreArm()
    {
        if (!lastArm) return;
        lastArm.localPosition = lastRest;
        if (!anim || !anim.enabled) lastArm.localRotation = lastBaseRot;
        lastArm = null;
    }

    void Restore()
    {
        RestoreArm();
        if (rageArm)
        {
            rageArm.localPosition = rageRest;
            rageArm.localRotation = rageBaseRot;
        }
    }

    void OnDisable() => Restore();
}
