using UnityEngine;
public static class ForgePalette {
    static Color H(string h){ ColorUtility.TryParseHtmlString(h, out var c); return c; }
    public static readonly Color Soot=H("#14110F"), Charcoal=H("#1F1A17"), CaveBrown=H("#3B2E25"), IronGrey=H("#5E5A57"),
        FurnaceOrange=H("#E8782A"), Ember=H("#FF9A3C"), OldGold=H("#D9A441"), Parchment=H("#D8C7A5"),
        BloodRed=H("#B3262E"), ArcaneBlue=H("#3E7BC4"), RuneCyan=H("#5FD0E0"), Verdant=H("#6FA05A"), Bone=H("#E9E1CF");
}
