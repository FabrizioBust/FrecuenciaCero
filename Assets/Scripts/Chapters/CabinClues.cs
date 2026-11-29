using UnityEngine;

namespace FrecuenciaCero
{
    // Las cuatro pistas del código del almacén. Se registran al abrir su documento (E) en cualquier habitación.
    // Orden: I Cocina, II Dormitorio, III Despacho, IV Baño. Código: 4172.
    public static class CabinClues
    {
        public const string Code = "4172";
        private static readonly string[] Documents = { "PreparacionCocina", "BaulDormitorio", "MapaDespacho", "BotiquinPared" };
        private static readonly string[] Roman = { "I", "II", "III", "IV" };
        private static MissionProgress owner;
        private static bool[] found = new bool[4];

        private static void Sync()
        {
            MissionProgress session = RetenMission.Session;
            if (owner != session) { owner = session; found = new bool[4]; }
        }
        public static int Count
        {
            get { Sync(); int n = 0; foreach (bool f in found) if (f) n++; return n; }
        }
        public static string Summary()
        {
            Sync();
            string text = "";
            for (int i = 0; i < 4; i++) text += (i > 0 ? " · " : "") + (found[i] ? Code[i].ToString() : "_");
            return text;
        }
        public static bool TryRegister(string documentName)
        {
            Sync();
            int index = System.Array.IndexOf(Documents, documentName);
            if (index < 0 || found[index]) return false;
            found[index] = true;
            RetenMission.Session.Objectives.Set("cabin_clues",
                "Encontrar las pistas del almacén (" + Count + "/4)  " + Summary());
            SurvivalPlayer.Notify("Pista " + Roman[index] + " anotada: " + Code[index] + "   (" + Count + "/4)");
            return true;
        }
    }

    // Detecta qué documento se está leyendo, sin tocar las escenas ni ForestDocument.
    public sealed class CabinClueWatcher : MonoBehaviour
    {
        private NarrativeDirector director;
        private float nextSearch;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindAnyObjectByType<CabinClueWatcher>() != null) return;
            GameObject o = new GameObject("Vigilante de pistas", typeof(CabinClueWatcher));
            DontDestroyOnLoad(o);
        }
        private void Update()
        {
            if (director == null)
            {
                if (Time.unscaledTime < nextSearch) return;
                nextSearch = Time.unscaledTime + .5f;
                director = FindAnyObjectByType<NarrativeDirector>();
                if (director == null) return;
            }
            DocumentDefinition open = director.Document;
            if (open != null) CabinClues.TryRegister(open.name);
        }
    }

    // Cerradura del almacén: pide el código de cuatro dígitos y desbloquea la puerta.
    public static class CabinStorageLock
    {
        private static bool open;
        public static void Open(SurvivalPlayer leo)
        {
            if (open || CodeEntryPanel.IsOpen || leo == null) return;
            open = true;
            leo.Cinematic = true;
            CodeEntryPanel panel = CodeEntryPanel.Open("CANDADO DEL ALMACÉN",
                "Cuatro dígitos, de la marca I a la IV  ·  pistas: " + CabinClues.Count + "/4",
                CabinClues.Code, OnSuccess, OnFailure, () => Release(leo));
            if (panel == null) Release(leo);
        }
        private static void OnSuccess()
        {
            RetenMission.Session.Chapters.UnlockStorage();
            RetenMission.Session.Objectives.Set("storage_open", "Entrar al almacén y salir hacia el funicular");
            SurvivalPlayer.Notify("El candado cede. El almacén está abierto.");
        }
        private static void OnFailure() { SurvivalPlayer.Notify("Clave incorrecta."); }
        private static void Release(SurvivalPlayer leo)
        {
            open = false;
            if (leo != null) leo.Cinematic = false;
        }
    }
}
