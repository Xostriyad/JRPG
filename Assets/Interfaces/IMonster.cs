using Assets.Entities;
using Assets.Interfaces;
using System.Collections.Generic;

public interface IMonster : ICombatant
{
    public CombatAction TakeAction(IEnumerable<IHero> heroes);
}
