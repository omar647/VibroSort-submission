using System.Collections.Generic;

public class VibroPattern
{
    public const int StepMs = 25;

    public readonly string name;
    public readonly float[] amp;
    public readonly float[] freq;

    public VibroPattern(string name, List<float> amp, List<float> freq)
    {
        this.name = name;
        this.amp = amp.ToArray();
        this.freq = freq.ToArray();
    }

    public float DurationSec => amp.Length * StepMs / 1000f;
}

public static class VibroPatterns
{
    public static readonly VibroPattern Concrete = new Builder("Concrete").On(550, 1f, 1f).Off(100).Build();

    public static readonly VibroPattern Squishy = new Builder("Squishy").Ramp(350, 0.15f, 0.8f, 0.3f).Ramp(350, 0.8f, 0.15f, 0.3f).Off(100).Build();

    public static readonly VibroPattern Chalky = new Builder("Chalky").On(25, 0.55f, 1f).Off(25).On(25, 0.3f, 1f).Off(75).On(25, 0.6f, 1f).Off(25).On(25, 0.35f, 1f).Off(50).On(25, 0.5f, 1f).Off(100).On(25, 0.3f, 1f).Off(25).On(25, 0.6f, 1f).Off(75).On(25, 0.4f, 1f).Off(25).On(25, 0.5f, 1f).Off(150).Build();

    public static readonly VibroPattern Bruisy = new Builder("Bruisy").On(150, 1f, 0.3f).Off(150).On(150, 1f, 0.3f).Off(200).Build();

    public static readonly VibroPattern Alien = new Builder("Alien").Repeat(3, b => b.On(75, 1f, 1f).Off(175)).Build();

    public static readonly VibroPattern Grab = new Builder("Grab").On(50, 0.6f, 1f).Off(200).Build();

    public static readonly VibroPattern Release = new Builder("Release").On(25, 0.5f, 1f).Off(50).On(25, 0.5f, 1f).Off(50).Build();

    public static readonly VibroPattern Landed = new Builder("Landed").On(75, 0.35f, 0.3f).Off(25).Build();

    public static readonly VibroPattern Tick = new Builder("Tick").On(25, 0.2f, 0.3f).Build();

    public static VibroPattern ForCategory(ObjectCategory c)
    {
        switch (c)
        {
            case ObjectCategory.Concrete: return Concrete;
            case ObjectCategory.Squishy: return Squishy;
            case ObjectCategory.Chalky: return Chalky;
            case ObjectCategory.Bruisy: return Bruisy;
            default: return Alien;
        }
    }

    public static VibroPattern Then(VibroPattern a, VibroPattern b)
    {
        var amp = new List<float>(a.amp);
        amp.AddRange(b.amp);
        var freq = new List<float>(a.freq);
        freq.AddRange(b.freq);
        return new VibroPattern(a.name + "+" + b.name, amp, freq);
    }

    class Builder
    {
        readonly string name;
        readonly List<float> amp = new List<float>();
        readonly List<float> freq = new List<float>();

        public Builder(string name) { this.name = name; }

        static int Steps(int ms) => ms / VibroPattern.StepMs;

        public Builder On(int ms, float a, float f)
        {
            for (int i = 0; i < Steps(ms); i++) { amp.Add(a); freq.Add(f); }
            return this;
        }

        public Builder Off(int ms) => On(ms, 0f, 0f);

        public Builder Ramp(int ms, float from, float to, float f)
        {
            int n = Steps(ms);
            for (int i = 0; i < n; i++) { amp.Add(from + (to - from) * i / (n - 1f)); freq.Add(f); }
            return this;
        }

        public Builder Repeat(int times, System.Func<Builder, Builder> body)
        {
            for (int i = 0; i < times; i++) body(this);
            return this;
        }

        public VibroPattern Build() => new VibroPattern(name, amp, freq);
    }
}
