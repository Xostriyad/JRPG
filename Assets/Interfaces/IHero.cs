using Assets.Entities;
using Assets.Enums;
using Assets.Interfaces;
using System.Collections.Generic;

public interface IHero : ICombatant
{
    public List<CombatActions> PossibleActions { get; }
    public CombatAction HeroAttackAction();

}
