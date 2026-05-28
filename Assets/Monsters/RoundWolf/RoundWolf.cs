using Assets.Entities;
using Assets.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Xml;
using UnityEngine;

public class RoundWolf : MonoBehaviour, IMonster
{
    Dictionary<string, GameObject> AnimationFrames = new();
    public bool IsAlive => Hp > 0;
    public Guid Id { get; set; }
    public int MaxHp { get; set; }
    public int Hp { get; set; } = 50;
    public float Readiness { get; set; }
    public void TickTock()
    {
        Readiness++;
    }
    void Awake()
    {
        foreach (Transform child in transform)
            AnimationFrames.Add(child.name, child.gameObject);

        foreach (var pair in AnimationFrames)
            pair.Value.SetActive(false);
        AnimationFrames["Standing"].SetActive(true);
    }
    public CombatAction TakeAction(IEnumerable<IHero> heroes)
    {
        var index = UnityEngine.Random.Range(0, heroes.Count());
        var target = new List<Guid> { heroes.ElementAt(index).Id };

        Readiness = 0;

        return new CombatAction
        {
            DamageType = DamageTypes.Physical,
            Targets = target,
            Damage = UnityEngine.Random.Range(20, 30)
        };
    }
    public Dictionary<DamageTypes, float> DamageResistances => new()
        {
            { DamageTypes.Physical, 1 },
            { DamageTypes.Magic, 1 },
            { DamageTypes.Fire, 1 },
            { DamageTypes.Ice, 1  },
            { DamageTypes.Life, -1 },
            { DamageTypes.Death, 1 }
        };
    public string Name => "Round Wolf";

    public Vector3 Position => gameObject.transform.position;

    public Quaternion Rotation => gameObject.transform.rotation;

    public int SelectionIndex { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public void TakeDamage(int damage)
    {
        Hp -= damage;
        Hp = Math.Max(Hp, 0);
        if (!IsAlive)
        {
            foreach (var pair in AnimationFrames)
                pair.Value.SetActive(false);
            AnimationFrames["Fallen"].SetActive(true);
        }
    }
}
