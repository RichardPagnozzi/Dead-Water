using UnityEngine;

namespace DeadWater.Gameplay.Data
{
    [CreateAssetMenu(menuName = "Dead Water/Game Definition")]
    public class GameDefinition : ScriptableObject
    {
        [SerializeField, HideInInspector] private string id = "";
        [SerializeField] private string displayName = "";
        [SerializeField, TextArea] private string description = "";
        [SerializeField] private Sprite icon = null;

        // The editor copies the asset GUID here for use in builds.
        public string Id => id;
        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
    }
}
