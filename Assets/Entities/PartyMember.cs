using UnityEngine.UIElements;

namespace Assets.Entities
{
    public class PartyMember
    {
        public VisualElement Container { get; set; }
        public Button Name {  get; set; }
        public Button Hp { get; set; }
        public ProgressBar Readiness { get; set;  }
    }
}
