using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction.HandPosing;

public class HapticHand : MonoBehaviour
{
    public HapticsManager hM;
    public OVRInput.Controller controller;

    public float touchRadius = 0.15f;
    public float grabRadius = 0.25f;
    public float sonarRadius = 0.6f;
    public float binHoverHeight = 0.35f;
    public float binHoverMargin = 0.06f;
    public float landWatchSec = 2.5f;
    public float gripOn = 0.55f;
    public float gripOff = 0.35f;
    public float maxThrowSpeed = 1.5f;

    static readonly List<HapticHand> hands = new List<HapticHand>();
    static SortInteractable[] objects = new SortInteractable[0];
    static BinCheck[] bins = new BinCheck[0];
    static float nextRefresh;

    SortInteractable held;
    SortInteractable touching;
    BinCheck hoveredBin;
    float nextSonarTick;
    float busyUntil;
    Rigidbody heldBody;
    Vector3 heldLocalPos;
    Quaternion heldLocalRot;
    Vector3 lastHand;
    Vector3 handVel;
    readonly List<(SortInteractable obj, float until)> landWatch = new List<(SortInteractable, float)>();

    void OnEnable() => hands.Add(this);
    void OnDisable() => hands.Remove(this);

    void Update()
    {
        RefreshSceneCache();
        Vector3 hand = transform.position;

        UpdateHeld(hand);
        WatchLandings();

        BinCheck bin = BinUnder(hand);
        bool replay = OVRInput.GetDown(OVRInput.Button.One, controller);

        if (held != null)
        {
            touching = null;
            if (replay)
            {
                hoveredBin = null;
                OneShot(Signature(held));
            }
            else if (Time.time < busyUntil)
                return;
            else if (bin != null)
                HoverBin(bin);
            else
                LeaveBin();
            return;
        }

        if (Time.time < busyUntil) return;

        SortInteractable near = Nearest(hand, touchRadius, false);
        if (near != null)
        {
            hoveredBin = null;
            if (near != touching || replay)
                hM.Play(controller, Signature(near), true, 0.8f);
            touching = near;
            return;
        }
        if (touching != null)
        {
            touching = null;
            hM.End(controller);
        }

        if (bin != null)
        {
            HoverBin(bin);
            return;
        }
        LeaveBin();
        Sonar(hand);
    }

    void UpdateHeld(Vector3 hand)
    {
        handVel = Vector3.Lerp(handVel, (hand - lastHand) / Mathf.Max(Time.deltaTime, 0.001f), 0.4f);
        lastHand = hand;
        float grip = OVRInput.Get(OVRInput.Axis1D.PrimaryHandTrigger, controller);

        if (held != null)
        {
            if (grip > gripOff)
            {
                held.transform.SetPositionAndRotation(transform.TransformPoint(heldLocalPos), transform.rotation * heldLocalRot);
                return;
            }
            heldBody.isKinematic = false;
            heldBody.velocity = Vector3.ClampMagnitude(handVel, maxThrowSpeed);
            BinCheck target = BinUnder(hand) ?? NearestBin(hand);
            if (target != null)
            {
                Vector3 c = target.GetComponent<Collider>().bounds.center;
                held.transform.position = new Vector3(c.x, Mathf.Max(hand.y, target.GetComponent<Collider>().bounds.max.y + 0.05f), c.z);
                heldBody.velocity = Vector3.zero;
            }
            heldBody.angularVelocity = Vector3.zero;
            OneShot(VibroPatterns.Release);
            landWatch.Add((held, Time.time + landWatchSec));
            held = null;
            heldBody = null;
            return;
        }

        if (grip < gripOn) return;
        SortInteractable o = touching != null && !ClaimedByAnyHand(touching) && !InAnyBin(touching) ? touching : Nearest(hand, grabRadius, true);
        if (o == null) return;
        held = o;
        heldBody = o.GetComponent<Rigidbody>();
        heldBody.isKinematic = true;
        heldLocalPos = transform.InverseTransformPoint(o.transform.position);
        heldLocalRot = Quaternion.Inverse(transform.rotation) * o.transform.rotation;
        touching = null;
        hoveredBin = null;
        OneShot(VibroPatterns.Then(VibroPatterns.Grab, Signature(o)));
    }

    void WatchLandings()
    {
        for (int i = landWatch.Count - 1; i >= 0; i--)
        {
            var w = landWatch[i];
            if (w.obj == null || Time.time > w.until || ClaimedByAnyHand(w.obj))
            {
                landWatch.RemoveAt(i);
            }
            else if (InAnyBin(w.obj))
            {
                if (held == null)
                {
                    touching = null;
                    hoveredBin = null;
                    OneShot(VibroPatterns.Landed);
                }
                landWatch.RemoveAt(i);
            }
        }
    }

    void HoverBin(BinCheck bin)
    {
        if (bin == hoveredBin) return;
        hoveredBin = bin;
        hM.Play(controller, VibroPatterns.ForCategory(bin.binCategory), true, 0.5f);
    }

    void OneShot(VibroPattern p)
    {
        hM.Play(controller, p);
        busyUntil = Time.time + p.DurationSec;
    }

    void LeaveBin()
    {
        if (hoveredBin == null) return;
        hoveredBin = null;
        hM.End(controller);
    }

    void Sonar(Vector3 hand)
    {
        if (hM.IsPlaying(controller) || Time.time < nextSonarTick) return;
        SortInteractable o = Nearest(hand, sonarRadius, true);
        if (o == null) return;
        float d = Distance(hand, o);
        hM.Play(controller, VibroPatterns.Tick);
        nextSonarTick = Time.time + Mathf.Lerp(0.07f, 0.6f, Mathf.InverseLerp(touchRadius, sonarRadius, d));
    }

    SortInteractable Nearest(Vector3 hand, float radius, bool skipSorted)
    {
        SortInteractable best = null;
        float bestD = radius;
        foreach (SortInteractable o in objects)
        {
            if (o == null || ClaimedByAnyHand(o)) continue;
            if (skipSorted && InAnyBin(o)) continue;
            float d = Distance(hand, o);
            if (d <= bestD) { bestD = d; best = o; }
        }
        return best;
    }

    BinCheck BinUnder(Vector3 hand)
    {
        foreach (BinCheck b in bins)
        {
            if (b == null) continue;
            Bounds bb = b.GetComponent<Collider>().bounds;
            bool insideXZ = hand.x > bb.min.x - binHoverMargin && hand.x < bb.max.x + binHoverMargin
                         && hand.z > bb.min.z - binHoverMargin && hand.z < bb.max.z + binHoverMargin;
            if (insideXZ && hand.y > bb.min.y && hand.y < bb.max.y + binHoverHeight) return b;
        }
        return null;
    }

    BinCheck NearestBin(Vector3 hand)
    {
        BinCheck best = null;
        float bestD = float.MaxValue;
        foreach (BinCheck b in bins)
        {
            if (b == null) continue;
            Bounds bb = b.GetComponent<Collider>().bounds;
            if (hand.y > bb.max.y + binHoverHeight) continue;
            float d = Vector2.Distance(new Vector2(hand.x, hand.z), new Vector2(bb.center.x, bb.center.z));
            if (d < bestD && d < bb.extents.x + bb.extents.z + 0.1f) { bestD = d; best = b; }
        }
        return best;
    }

    static bool InAnyBin(SortInteractable o)
    {
        foreach (BinCheck b in bins)
            if (b != null && b.GetComponent<Collider>().bounds.Contains(o.transform.position)) return true;
        return false;
    }

    static float Distance(Vector3 hand, SortInteractable o)
    {
        Collider c = o.GetComponent<Collider>();
        Vector3 p = c != null ? c.bounds.ClosestPoint(hand) : o.transform.position;
        return Vector3.Distance(hand, p);
    }

    static bool ClaimedByAnyHand(SortInteractable o)
    {
        foreach (HapticHand h in hands) if (h.held == o) return true;
        return false;
    }

    static VibroPattern Signature(SortInteractable o) => VibroPatterns.ForCategory(o.GetCategory());

    static void RefreshSceneCache()
    {
        if (Time.time < nextRefresh) return;
        nextRefresh = Time.time + 0.5f;
        objects = FindObjectsOfType<SortInteractable>();
        foreach (SortInteractable o in objects)
            foreach (HandGrabInteractable g in o.GetComponentsInChildren<HandGrabInteractable>())
                g.enabled = false;
        bins = FindObjectsOfType<BinCheck>();
    }
}
