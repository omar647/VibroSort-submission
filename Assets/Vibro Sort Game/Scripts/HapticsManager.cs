using UnityEngine;
using TMPro;

public class HapticsManager : MonoBehaviour
{
    public TextMeshProUGUI debugText;

    class Channel
    {
        public OVRInput.Controller controller;
        public VibroPattern pattern;
        public float startTime;
        public float gapSec;
        public bool loop;
        public bool buzzing;
    }

    readonly Channel left = new Channel { controller = OVRInput.Controller.LTouch };
    readonly Channel right = new Channel { controller = OVRInput.Controller.RTouch };

    void Start()
    {
        if (debugText != null) debugText.text = "";
    }

    Channel Get(OVRInput.Controller c) => c == OVRInput.Controller.LTouch ? left : right;

    public void Play(OVRInput.Controller c, VibroPattern p, bool loop = false, float gapSec = 0f)
    {
        Channel ch = Get(c);
        ch.pattern = p;
        ch.loop = loop;
        ch.gapSec = gapSec;
        ch.startTime = Time.time;
    }

    public void PlayIfDifferent(OVRInput.Controller c, VibroPattern p, bool loop, float gapSec)
    {
        Channel ch = Get(c);
        if (ch.pattern == p && ch.loop == loop) return;
        Play(c, p, loop, gapSec);
    }

    public bool IsPlaying(OVRInput.Controller c)
    {
        Channel ch = Get(c);
        return ch.pattern != null && (ch.loop || Time.time - ch.startTime < ch.pattern.DurationSec);
    }

    public bool IsPlaying(OVRInput.Controller c, VibroPattern p) => Get(c).pattern == p && IsPlaying(c);

    public void End(OVRInput.Controller c)
    {
        Get(c).pattern = null;
    }

    void Update()
    {
        Drive(left);
        Drive(right);
    }

    void Drive(Channel ch)
    {
        float a = 0f, f = 0f;
        if (ch.pattern != null)
        {
            float t = Time.time - ch.startTime;
            float period = ch.pattern.DurationSec + ch.gapSec;
            if (ch.loop) t %= period;
            int i = (int)(t * 1000f) / VibroPattern.StepMs;
            if (i < ch.pattern.amp.Length)
            {
                a = ch.pattern.amp[i];
                f = ch.pattern.freq[i];
            }
            else if (!ch.loop)
            {
                ch.pattern = null;
            }
        }

        if (a > 0f)
        {
            OVRInput.SetControllerVibration(f, a, ch.controller);
            ch.buzzing = true;
        }
        else if (ch.buzzing)
        {
            OVRInput.SetControllerVibration(0f, 0f, ch.controller);
            ch.buzzing = false;
        }
    }

    void OnDisable()
    {
        OVRInput.SetControllerVibration(0f, 0f, OVRInput.Controller.LTouch);
        OVRInput.SetControllerVibration(0f, 0f, OVRInput.Controller.RTouch);
    }
}
