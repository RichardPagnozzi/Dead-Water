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

        // Baked by the catalog editor so builds never need UnityEditor APIs.
        public string Id => id;
        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
    }
}
