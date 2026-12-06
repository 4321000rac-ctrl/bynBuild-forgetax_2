using UnityEngine;
using UnityEngine.Events;
/// Visual/logic helper for a charge meter + temporary active state. Duration/charge rules are YOURS to define
/// (the exact original values are unverified).
public class FrenzyMeter : MonoBehaviour {
    [SerializeField] float chargePerHit = 0.1f, activeSeconds = 6f;
    [SerializeField] UnityEvent onFull, onActivated, onEnded;
    [SerializeField] UnityEngine.UI.Image fill;
    public float Charge { get; private set; }
    public bool Active { get; private set; }
    float t;
    public void AddHit(){ if (Active) return; Charge = Mathf.Clamp01(Charge + chargePerHit); Refresh(); if (Charge >= 1f) onFull.Invoke(); }
    public void Activate(){ if (Charge < 1f || Active) return; Active = true; t = activeSeconds; onActivated.Invoke(); }
    void Update(){
        if (!Active) return;
        t -= Time.deltaTime; Charge = Mathf.Clamp01(t / activeSeconds); Refresh();
        if (t <= 0){ Active = false; Charge = 0; Refresh(); onEnded.Invoke(); }
    }
    void Refresh(){ if (fill) fill.fillAmount = Charge; }
}
