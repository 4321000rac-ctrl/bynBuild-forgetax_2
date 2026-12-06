using UnityEngine;
public enum RelicRarity { Common, Uncommon, Rare, Epic, Legendary } // proposed categories, not original
public enum RelicCategory { AncientMetal, MagicCrystal, Cursed, Dragon, Religious, RuneStone, Jewelry, Mechanical, Medieval, RareMagic }
[CreateAssetMenu(menuName="Forge/Relic", fileName="Relic_")]
public class RelicData : ScriptableObject {
    public string id;
    public string displayName;          // placeholder, set your own names
    [TextArea] public string description; // placeholder text
    public RelicCategory category;
    public RelicRarity rarity;
    public Sprite icon;
    public GameObject model;
    public AudioClip rewardSfx;
    public string notes;                // editable metadata
}
