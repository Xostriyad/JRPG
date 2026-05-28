using Assets.Common;
using Assets.Entities;
using Assets.Enums;
using Assets.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Controllers
{
    public class CombatController : MonoBehaviour
    {
        List<IMonster> Monsters = new();
        List<IHero> Heroes = new();
        List<ICombatant> Combatants = new();
        public List<GameObject> CombatantObjects;
        public CombatTerminal terminal;
        public GameObject FloatingText;
        CombatState CombatState = CombatState.ClockTicking;
        IHero ActiveHero;
        CombatActions PlayerSelectedAction = CombatActions.None;
        void Awake()
        {
            FillLists();
            RollForInitiative();
            RandomUpThoseCombatants();
            UpdateMonsterNames();
            UpdateHeroInfo();
            SetActionButtonEvents();
            SetTargetButtonEvents();
            Combatants = Monsters.Concat<ICombatant>(Heroes).ToList();
        }
        void SetActionButtonEvents()
        {
            var actionButtons = terminal.GetActionButtons();
            actionButtons[CombatActions.Attack].clicked += OnAttackClicked;
            actionButtons[CombatActions.Items].clicked += OnItemsClicked;
            actionButtons[CombatActions.Magic].clicked += OnMagicClicked;
            actionButtons[CombatActions.Summon].clicked += OnSummonClicked;
            actionButtons[CombatActions.Defend].clicked += OnDefendClicked;
        }

        

        void SetTargetButtonEvents()
        {
            var targetButtons = terminal.GetMonsterButtons();

            targetButtons[0].clicked += MonsterZeroClicked;
            targetButtons[1].clicked += MonsterOneClicked;
        }
        void RandomUpThoseCombatants()
        {
            foreach (var y in Heroes)
            {
                y.Id = Guid.NewGuid();
                y.MaxHp = UnityEngine.Random.Range(10, 75);
                y.Hp = UnityEngine.Random.Range(25, y.MaxHp);
            }
        }
        void UpdateHeroInfo() => terminal.SetPartyMembers(Heroes);
        void UpdateMonsterNames() => terminal.SetEnemies(Monsters);
        void FillLists()
        {
            foreach(var x in CombatantObjects)
            {
                if (x.TryGetComponent<IMonster>( out IMonster monster)) Monsters.Add(monster);
                if (x.TryGetComponent<IHero>(out IHero hero)) Heroes.Add(hero);
            }
        }
        void FixedUpdate()
        {
            switch(CombatState)
            {
                case CombatState.ClockTicking:
                    {
                        WhoIsReady();
                        MoveTheClock();
                        UpdateHeroInfo();
                    };
                    break;
            }
        }
        void MoveTheClock()
        {
            foreach (var x in Monsters.Where(x=> x.IsAlive))
                x.TickTock();
            foreach (var y in Heroes.Where(x => x.IsAlive))
                y.TickTock();
        }
        void WhoIsReady()
        {
            foreach (var monster in Monsters)
            {
                if (monster.Readiness < 100) continue;
                var combatAction = monster.TakeAction(Heroes.Where(x=> x.IsAlive));
                ProcessAttackAction(combatAction);
            }
            foreach(var hero in Heroes)
            {
                if(hero.Readiness < 100) continue;
                terminal.LoadActionPanelForHero(hero);
                CombatState = CombatState.PlayerSelectAction;
                ActiveHero = hero;
            }
        }
        void ProcessAttackAction(CombatAction combatAction)
        {
            foreach(var target in combatAction.Targets)
            {
                var victim = Combatants.Where(x => x.Id == target).First();
                var hpDelta = (int)Math.Floor(combatAction.Damage * victim.DamageResistances[combatAction.DamageType]);
                
                var textLabel = GameObjectBuffer.GetObject(FloatingText, victim.Position, victim.Rotation);
                victim.TakeDamage(hpDelta);
                textLabel.GetComponent<FloatingText>().SetText(hpDelta.ToString());
            }
        }
        void RollForInitiative()
        {
            foreach (var x in Monsters)
                x.Readiness = UnityEngine.Random.Range(0, 100);
            foreach (var y in Heroes)
                y.Readiness = UnityEngine.Random.Range(0, 100);
        }
        void OnDefendClicked()
        {
            if (CombatState != CombatState.PlayerSelectAction) return;
            terminal.SetAnnoucementMessage("Defend Clicked");
            CombatState = CombatState.ClockTicking;
            ActiveHero.Readiness = 0;
        }
        void OnItemsClicked()
        {
            if (CombatState != CombatState.PlayerSelectAction) return;
            terminal.SetAnnoucementMessage("Items Clicked");
        }
        void OnMagicClicked()
        {
            if (CombatState != CombatState.PlayerSelectAction) return;
            terminal.SetAnnoucementMessage("Magic Clicked");
        }
        void OnSummonClicked()
        {
            if (CombatState != CombatState.PlayerSelectAction) return;
            terminal.SetAnnoucementMessage("Summon Clicked");
        }
        void OnAttackClicked()
        {
            if (CombatState != CombatState.PlayerSelectAction) return;

            PlayerSelectedAction = CombatActions.Attack;
            terminal.SetAnnoucementMessage("Attack Clicked");
            terminal.ResetAndHideActionPanel();
            ActiveHero.Readiness = 0;
            CombatState = CombatState.PlayerSelectTarget;
        }
        void MonsterZeroClicked()
        {
            if(CombatState != CombatState.PlayerSelectTarget) return;
            
            terminal.SetAnnoucementMessage($"{Monsters[0].Name}, 0, has been clicked");
            if(PlayerSelectedAction == CombatActions.Attack)
            {
                var combatAction = ActiveHero.HeroAttackAction();
                var victim = Monsters[0];
                var hpDelta = (int)Math.Floor(combatAction.Damage * victim.DamageResistances[combatAction.DamageType]);
                var textLabel = GameObjectBuffer.GetObject(FloatingText, victim.Position, victim.Rotation);
                victim.TakeDamage(hpDelta);
                textLabel.GetComponent<FloatingText>().SetText(hpDelta.ToString());
            }
            CombatState = CombatState.ClockTicking;
        }
        void MonsterOneClicked()
        {
            if (CombatState != CombatState.PlayerSelectTarget) return;

            terminal.SetAnnoucementMessage($"{Monsters[1].Name}, 1, has been clicked");
            if (PlayerSelectedAction == CombatActions.Attack)
            {
                var combatAction = ActiveHero.HeroAttackAction();
                var victim = Monsters[1];
                var hpDelta = (int)Math.Floor(combatAction.Damage * victim.DamageResistances[combatAction.DamageType]);
                var textLabel = GameObjectBuffer.GetObject(FloatingText, victim.Position, victim.Rotation);
                victim.TakeDamage(hpDelta);
                textLabel.GetComponent<FloatingText>().SetText(hpDelta.ToString());
            }
            CombatState = CombatState.ClockTicking;
        }
    }
}
