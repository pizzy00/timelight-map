// Copyright (C) 2026 TimeLight Map contributors
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Globalization;

namespace TimeLightMap;

internal enum ContextMode { Auto, Cycle, Off }
internal enum Topic { Down, Fight, Spotted, Hurt, Hostiles, Route, Trader, Place, Squad, Count }

/// <summary>One short update about the current map. Inputs come from the same pass as the visible marks.
/// The timer is presentation time only. No camera, selection or simulation state is changed.</summary>
internal sealed class MapContext
{
    internal struct Item
    {
        public double X, Y, Z, DistanceSquared;
        public int Count;
        public string Name;
    }

    readonly Item[] items = new Item[(int)Topic.Count];
    static readonly string[] Compass = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
    static readonly string[] Titles = { "DOWN", "FIGHT", "SPOTTED", "HURT", "HOSTILES", "DESTINATION", "TRADER", "PLACE", "SQUAD" };
    double originX, originZ, nextChange, nextText;
    bool advance;
    public ContextMode Mode { get; private set; } = ContextMode.Auto;
    public Topic Current { get; private set; } = Topic.Count;
    public Item Focus => Current == Topic.Count ? default : items[(int)Current];
    public string Caption { get; private set; }
    public string ShortCaption { get; private set; }
    public bool Enabled => Mode != ContextMode.Off;
    public static bool Parse(string value, out ContextMode mode)
    {
        mode = ContextMode.Auto;
        switch (value?.Trim().ToLowerInvariant())
        {
            case "auto": return true;
            case "cycle": mode = ContextMode.Cycle; return true;
            case "off": mode = ContextMode.Off; return true;
            default: return false;
        }
    }

    public void Set(ContextMode mode)
    {
        Mode = mode;
        Current = Topic.Count;
        Caption = ShortCaption = null;
        nextChange = nextText = 0;
        advance = false;
    }

    public void Next() => advance = true;

    public void Begin(double x, double z)
    {
        (originX, originZ) = (x, z);
        Array.Clear(items);
    }

    public void Offer(Topic topic, double x, double y, double z, string name = null)
    {
        if (!Enabled) return;
        double dx = x - originX, dz = z - originZ;
        double d = dx * dx + dz * dz;
        if (!double.IsFinite(d) || !double.IsFinite(y)) return;
        ref var best = ref items[(int)topic];
        if (++best.Count > 1 && (topic == Topic.Squad ? d <= best.DistanceSquared : d >= best.DistanceSquared)) return;
        (best.X, best.Y, best.Z, best.DistanceSquared, best.Name) = (x, y, z, d, name);
    }

    public void Update(double now)
    {
        int limit = items.Length;
        if (Mode == ContextMode.Auto)
        {
            // Only rotate between urgent reports while a squad member is down, fighting or spotted.
            for (int i = 0; i <= (int)Topic.Spotted; i++)
                if (items[i].Count != 0) { limit = (int)Topic.Spotted + 1; break; }
        }
        int old = (int)Current;
        bool valid = old < limit && items[old].Count > 0;
        if (!valid || advance || now >= nextChange)
        {
            int first = valid ? old + 1 : 0;
            Current = Topic.Count;
            for (int i = 0; i < limit; i++)
            {
                int k = (first + i) % limit;
                if (items[k].Count == 0) continue;
                Current = (Topic)k;
                break;
            }
            nextChange = now + (Mode == ContextMode.Auto ? 7 : 5);
            nextText = 0;
            advance = false;
        }
        if (Current == Topic.Count) { Caption = ShortCaption = null; return; }
        if (now < nextText) return;
        nextText = now + 0.25;
        var item = Focus;
        string title = Titles[(int)Current];
        if (Current == Topic.Squad)
        {
            ShortCaption = $"SQUAD   {item.Count}";
            Caption = item.Count < 2 ? ShortCaption : ShortCaption + "   " + (Math.Sqrt(item.DistanceSquared) / MapMath.UnitsPerMetre).ToString("0", CultureInfo.InvariantCulture) + " m out";
            return;
        }
        if (Current == Topic.Place && !string.IsNullOrWhiteSpace(item.Name))
            title = CaptionText.Escape(item.Name);
        else if (Current != Topic.Route && item.Count > 1)
            title += " x" + item.Count.ToString(CultureInfo.InvariantCulture);
        double metres = Math.Sqrt(item.DistanceSquared) / MapMath.UnitsPerMetre;
        string range = metres < 1 ? "HERE" : Direction(item.X - originX, item.Z - originZ) + "  " +
            (metres < 1000 ? metres.ToString("0", CultureInfo.InvariantCulture) + " m"
                           : (metres / 1000).ToString("0.0", CultureInfo.InvariantCulture) + " km");
        Caption = title + "   " + range;
        ShortCaption = Titles[(int)Current] + "   " + range;
    }

    internal static string Direction(double dx, double dz) =>
        Compass[(int)Math.Round(Math.Atan2(dx, -dz) * 4 / Math.PI) & 7];
}
