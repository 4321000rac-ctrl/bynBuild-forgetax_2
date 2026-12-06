using System.Collections.Generic;
using UnityEngine;
/// Simple pooled one-shot particle player (sparks, impact, smoke). Keeps GC and instantiate cost off the hammer hit.
public class ForgeVfxPool : MonoBehaviour {
    [System.Serializable] public class Entry { public string key; public ParticleSystem prefab; public int size = 6; }
    [SerializeField] Entry[] entries;
    readonly Dictionary<string, Queue<ParticleSystem>> pools = new();
    void Awake(){
        foreach (var e in entries){
            var q = new Queue<ParticleSystem>();
            for (int i=0;i<e.size;i++){ var p = Instantiate(e.prefab, transform); p.gameObject.SetActive(false); q.Enqueue(p); }
            pools[e.key] = q;
        }
    }
    public void Play(string key, Vector3 pos, Quaternion rot = default){
        if (!pools.TryGetValue(key, out var q)) return;
        var p = q.Dequeue(); q.Enqueue(p);
        p.transform.SetPositionAndRotation(pos, rot == default ? Quaternion.identity : rot);
        p.gameObject.SetActive(true); p.Clear(); p.Play();
    }
}
