using UnityEngine;

namespace FrecuenciaCero
{
    [CreateAssetMenu(menuName = "Frecuencia Cero/Inventario de supervivencia")]
    public sealed class SurvivalInventorySettings : ScriptableObject
    {
        [Header("Salud de Leo")]
        [SerializeField, Min(1), Tooltip("Vida máxima; una sesión nueva comienza con toda la salud.")]
        private int maximumHealth = SurvivalProgress.DefaultMaximumHealth;
        [Header("Pilas de repuesto")]
        [SerializeField, Min(1)] private int maximumBatteries = SurvivalProgress.DefaultMaximumBatteries;
        [SerializeField, Min(0), Tooltip("Solo se entregan al crear una sesión nueva, nunca al cambiar de escena o reintentar.")]
        private int initialBatteries = SurvivalProgress.DefaultInitialBatteries;
        [Header("Botiquines")]
        [SerializeField, Min(1)] private int maximumMedkits = SurvivalProgress.DefaultMaximumMedkits;
        public int MaximumHealth => Mathf.Max(1, maximumHealth);
        public int MaximumBatteries => Mathf.Max(1, maximumBatteries);
        public int InitialBatteries => Mathf.Clamp(initialBatteries, 0, MaximumBatteries);
        public int MaximumMedkits => Mathf.Max(1, maximumMedkits);
        public static SurvivalProgress CreateProgress()
        {
            var settings = Resources.Load<SurvivalInventorySettings>("FrecuenciaCero/InventorySettings");
            return settings != null
                ? new SurvivalProgress(settings.MaximumHealth, settings.MaximumBatteries, settings.InitialBatteries, settings.MaximumMedkits)
                : new SurvivalProgress();
        }
        private void OnValidate()
        {
            maximumHealth = MaximumHealth;
            maximumBatteries = MaximumBatteries;
            initialBatteries = InitialBatteries;
            maximumMedkits = MaximumMedkits;
        }
    }
}
