using Assets.Entities;
using Assets.Enums;
using Assets.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

namespace Assets.Heros.Mage
{
    public class Mage : MonoBehaviour, IHero
    {
        Dictionary<string, GameObject> AnimationFrames = new();
        void Awake()
        {
            foreach (Transform child in transform)
                AnimationFrames.Add(child.name, child.gameObject);

            foreach (var pair in AnimationFrames)
                pair.Value.SetActive(false);
            AnimationFrames["Standing"].SetActive(true);
        }
        public bool IsAlive => Hp > 0;
        public List<CombatActions> PossibleActions => new() { CombatActions.Attack, CombatActions.Defend, CombatActions.Magic, CombatActions.Items };
        public Guid Id { get; set; }
        public int MaxHp { get; set; }
        public int Hp { get; set; }
        public float Readiness { get; set; }
        public void TickTock()
        {
            Readiness++;
        }
        public string Name => "Winston";
        public Dictionary<DamageTypes, float> DamageResistances => new()
        {
            { DamageTypes.Physical, 1 },
            { DamageTypes.Magic, 1 },
            { DamageTypes.Fire, 1 },
            { DamageTypes.Ice, 1  },
            { DamageTypes.Life, -1 },
            { DamageTypes.Death, 1 }
        };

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

        public CombatAction HeroAttackAction()
        {
            return new CombatAction { Damage = 25, DamageType = DamageTypes.Physical };
        }
    }
}
