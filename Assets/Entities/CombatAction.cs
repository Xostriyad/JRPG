using Assets.Enums;
using Assets.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.Entities
{
    public class CombatAction
    {
        public CombatActions ActionType { get; set; }
        public DamageTypes DamageType { get; set; }
        public List<Guid> Targets { get; set; }
        public int Damage { get; set; }
    }
}
