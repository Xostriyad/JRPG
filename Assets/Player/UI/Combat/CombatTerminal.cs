using Assets.Entities;
using Assets.Enums;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class CombatTerminal : MonoBehaviour
{
    VisualElement _ui;
    VisualElement Ui 
    { 
        get
        {
            _ui ??= GetComponent<UIDocument>().rootVisualElement;
            return _ui;
        }
        set { }
    }
    VisualElement ActionPanel;
    List<Button> Enemies = new();
    List<PartyMember> PartyMembers = new();
    Label AnnouncementText;
    Dictionary<CombatActions, Button> ActionPanelButtons;
    void Awake()
    {
        AnnouncementText = Ui.Q<Label>("announcementText");
    }
    public void SetAnnoucementMessage(string message) => AnnouncementText.text = message;
    public void SetEnemies(List<IMonster> monsters)
    {
        if (Enemies.Count == 0) LoadEnemiesPanel();

        for(int i = 0; i < monsters.Count; i++) 
        {
            Enemies[i].text = monsters[i].Name;
            Enemies[i].style.display = DisplayStyle.Flex;
        }
    }
    public void SetPartyMembers(List<IHero> heroes)
    {
        if (PartyMembers.Count == 0) LoadPartyPanel();
        for(int i = 0;  i < heroes.Count; i++)
        {
            PartyMembers[i].Name.text = heroes[i].Name;
            PartyMembers[i].Hp.text = $"{heroes[i].Hp} / {heroes[i].MaxHp}";
            PartyMembers[i].Readiness.value = heroes[i].Readiness;
            PartyMembers[i].Container.style.display = DisplayStyle.Flex;
        }
    }
    public void LoadActionPanelForHero(IHero hero)
    {
        ActionPanel.visible = true;
        foreach (var action in hero.PossibleActions) 
            ActionPanelButtons[action].style.display = DisplayStyle.Flex;
    }
    void LoadPartyPanel()
    {
        for(int i = 0; i<4; i++)
        {
            PartyMembers.Add(
                new PartyMember
                {
                    Container = Ui.Q<VisualElement>($"heroContainer{i}"),
                    Name = Ui.Q<Button>($"hero{i}"),
                    Hp = Ui.Q<Button>($"heroHp{i}"),
                    Readiness = Ui.Q<ProgressBar>($"heroReady{i}"),
                });
        }
        foreach (var x in PartyMembers)
            x.Container.style.display = DisplayStyle.None;
    }
    void LoadEnemiesPanel()
    {
        for (int i = 0; i < 8; i++)
        {
            var temp = Ui.Q<Button>($"enemy{i}");
            Enemies.Add(temp);
        }
        foreach (var button in Enemies)
        {
            //button.focusable = false;
            //button.pickingMode = PickingMode.Ignore;
            button.style.display = DisplayStyle.None;
        }
    }
    void LoadActionsPanel()
    {
        ActionPanel = Ui.Q<VisualElement>($"actions");

        ActionPanelButtons = new Dictionary<CombatActions, Button>
        {
            { CombatActions.Attack, Ui.Q<Button>("action0") },
            { CombatActions.Summon, Ui.Q<Button>("action1") },
            { CombatActions.Magic, Ui.Q<Button>("action2") },
            { CombatActions.Items, Ui.Q<Button>("action3") },
            { CombatActions.Defend, Ui.Q<Button>("action4") },
            { CombatActions.Scrolls, Ui.Q<Button>("action5") }
        };
        ResetAndHideActionPanel();
    }
    public Dictionary<CombatActions, Button> GetActionButtons()
    {
        LoadActionsPanel();
        return ActionPanelButtons;
    }
    public List<Button> GetMonsterButtons()
    {
        return Enemies;
    }
    public void ResetAndHideActionPanel()
    {
        foreach (var button in ActionPanelButtons)
           button.Value.style.display = DisplayStyle.None;
        ActionPanel.visible = false;
    }
}
