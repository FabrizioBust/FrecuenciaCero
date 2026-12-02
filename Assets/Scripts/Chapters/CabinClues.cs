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
        private static readonly string[] Places = { "cocina: mesa de preparación", "dormitorio: baúl", "despacho: mapa", "baño: botiquín de pared" };

        public static int IndexOf(string documentName) => System.Array.IndexOf(Documents, documentName);
        public static bool Found(int index) => RetenMission.Session.Chapters.HasClue("clue_" + (index + 1));
        public static string RemainingLocations()
        {
            string text = "";
            for (int i = 0; i < 4; i++) if (!Found(i)) text += (text.Length > 0 ? "; " : "") + Places[i];
            return text;
        }
        public static int Count
        {
            get { int n = 0; for (int i = 0; i < 4; i++) if (Found(i)) n++; return n; }
        }
        public static string Summary()
        {
            string text = "";
            for (int i = 0; i < 4; i++) text += (i > 0 ? " · " : "") + (Found(i) ? Code[i].ToString() : "_");
            return text;
        }
        public static bool TryRegister(string documentName)
        {
            int index = System.Array.IndexOf(Documents, documentName);
            if (index < 0 || Found(index)) return false;
            RetenMission.Session.DiscoverCabinClue("clue_" + (index + 1));
            SurvivalPlayer.Notify("Pista " + Roman[index] + " anotada: " + Code[index] + "   (" + Count + "/4)");
            return true;
        }
    }

    // Detecta qué documento se está leyendo, sin tocar las escenas ni ForestDocument.
    public sealed class CabinClueWatcher : MonoBehaviour
    {
        private NarrativeDirector director;
        private float nextSearch;

        private void OnEnable() => UnityEngine.SceneManagement.SceneManager.sceneLoaded += MarkScene;
        private void OnDisable() => UnityEngine.SceneManagement.SceneManager.sceneLoaded -= MarkScene;
        private static void MarkScene(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            if (!scene.name.StartsWith("N2_Cabana")) return;
            foreach (var root in scene.GetRootGameObjects())
            foreach (var document in root.GetComponentsInChildren<ForestDocument>())
                if (CabinClues.IndexOf(document.DocumentName) >= 0 && document.GetComponent<CabinClueMarker>() == null)
                    document.gameObject.AddComponent<CabinClueMarker>();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindAnyObjectByType<CabinClueWatcher>() != null) return;
            GameObject o = new GameObject("Vigilante de pistas", typeof(CabinClueWatcher));
            DontDestroyOnLoad(o);
            MarkScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), UnityEngine.SceneManagement.LoadSceneMode.Single);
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
                "Marcas I a IV · " + CabinClues.Count + "/4 · " + CabinClues.Summary(),
                CabinClues.Code, OnSuccess, OnFailure, () => Release(leo));
            if (panel == null) Release(leo);
        }
        private static void OnSuccess()
        {
            RetenMission.Session.UnlockCabinStorage();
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
