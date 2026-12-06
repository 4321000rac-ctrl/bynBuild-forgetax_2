using UnityEngine;
/// Switches a sword between visual states at runtime without rebuilding the scene.
/// Uses MaterialPropertyBlock (SRP Batcher friendly, no material instances).
/// Shader needs: _BaseColor, _EmissionColor (URP/Lit). Optional custom _CrackAmount (Shader Graph).
public class SwordConditionController : MonoBehaviour {
    [System.Serializable] public class State {
        public SwordCondition condition;
        public Color tint = Color.white;
        [ColorUsage(false,true)] public Color emission = Color.black;
        [Range(0,1)] public float crack;
        public GameObject crackOverlay;      // optional decal / mesh
        public GameObject[] brokenParts;     // optional split halves for Broken
        public ParticleSystem vfx;           // optional one-shot VFX
    }
    [SerializeField] Renderer[] renderers;
    [SerializeField] State[] states;
    [SerializeField] SwordCondition start = SwordCondition.New;
    public SwordCondition Current { get; private set; }
    MaterialPropertyBlock mpb;
    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int Emission = Shader.PropertyToID("_EmissionColor");
    static readonly int Crack = Shader.PropertyToID("_CrackAmount");
    void Awake(){ mpb = new MaterialPropertyBlock(); SetCondition(start); }
    public void SetCondition(SwordCondition c){
        Current = c;
        foreach (var s in states){
            bool on = s.condition == c;
            if (s.crackOverlay) s.crackOverlay.SetActive(on);
            if (s.brokenParts != null) foreach (var p in s.brokenParts) if (p) p.SetActive(on);
            if (!on) continue;
            foreach (var r in renderers){
                if (!r) continue;
                r.GetPropertyBlock(mpb);
                mpb.SetColor(BaseColor, s.tint);
                mpb.SetColor(Emission, s.emission);
                mpb.SetFloat(Crack, s.crack);
                r.SetPropertyBlock(mpb);
            }
            if (s.vfx) s.vfx.Play();
        }
    }
    /// Convenience: map hammer outcome to a visual state (gameplay rules stay in your game logic).
    public void ApplyOutcome(HammerOutcome o){
        switch(o){
            case HammerOutcome.Destroy: SetCondition(SwordCondition.Broken); break;
            case HammerOutcome.Damage: SetCondition(Current==SwordCondition.Damaged?SwordCondition.Cracked:SwordCondition.Damaged); break;
            case HammerOutcome.Maintain: break;
            case HammerOutcome.Success: SetCondition(SwordCondition.Improved); break;
            case HammerOutcome.GreatSuccess: SetCondition(SwordCondition.Glowing); break;
        }
    }
}
