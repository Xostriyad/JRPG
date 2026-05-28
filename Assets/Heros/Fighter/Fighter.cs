using Assets.Entities;
using Assets.Enums;
using Assets.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Heros.Fighter
{
    public class Fighter : MonoBehaviour, IHero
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
        public List<CombatActions> PossibleActions => new() { CombatActions.Attack, CombatActions.Defend, CombatActions.Items };
        public Guid Id { get; set; }
        public int MaxHp { get; set; }
        public int Hp { get; set; }
        public float Readiness { get; set; }
        public string Name => "Frank";

        public Dictionary<DamageTypes, float> DamageResistances => new()
        {
            { DamageTypes.Physical, 1 },
            { DamageTypes.Magic, 1 },
            { DamageTypes.Fire, 1 },
            { DamageTypes.Ice, 1  },
            { DamageTypes.Life, -1 },
            { DamageTypes.Death, 1 }
        };

        public void TickTock()
        {
            Readiness++;
        }

        public void TakeDamage(int damage)
        {
            Hp -= damage;      
            Hp = Math.Max(Hp, 0);
            if(!IsAlive)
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

        public Vector3 Position => gameObject.transform.position;

        public Quaternion Rotation => gameObject.transform.rotation;

        public int SelectionIndex { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
