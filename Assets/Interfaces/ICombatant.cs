using Assets.Entities;
using Assets.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Interfaces
{
    public interface ICombatant
    {
        public int SelectionIndex { get; set; }
        public void TakeDamage(int damage);
        public bool IsAlive { get; }
        public Vector3 Position { get; } 
        public Quaternion Rotation { get; }
        public Guid Id { get; set; }
        public float Readiness { get; set; }
        public int MaxHp { get; set; }
        public int Hp { get; set; }
        public void TickTock();
        public string Name { get; }
        public Dictionary<DamageTypes, float> DamageResistances { get; }
    }
}
