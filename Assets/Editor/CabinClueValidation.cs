using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

// Editor-only checks, explicitly requested by menu/Run.txt; never saves scenes or preferences.
[InitializeOnLoad]
public static class CabinClueValidation
{
    static string Folder => Path.GetFullPath(Path.Combine(Application.dataPath, "../Temp/PistasNivel2"));
    static readonly Stack<IEnumerator> tasks = new Stack<IEnumerator>();
    static readonly List<string> report = new List<string>();
    static Keyboard keyboard;
    static Key[] keys = Array.Empty<Key>();
    static InputSettings.BackgroundBehavior oldBackground;
    static InputSettings.EditorInputBehaviorInPlayMode oldInput;
    static int failures;
    static bool oldRunInBackground;
    static double deadline;
    static CabinClueValidation()
    {
        EditorApplication.delayCall += () =>
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(Path.Combine(Folder, "EstadoEditor.txt"), "Play=" + EditorApplication.isPlaying + " Dirty=" + SceneManager.GetActiveScene().isDirty + " Scene=" + SceneManager.GetActiveScene().path + " OutlineOverlay=" + (typeof(InteractionOutline).GetField("clueCanvas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) != null));
        };
        EditorApplication.update += Tick;
        EditorApplication.delayCall += () => { if (EditorApplication.isPlaying && SessionState.GetBool("FC.Clues.Test", false) && tasks.Count == 0) Start(); };
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("FC.Clues.Test", false)) Start();
            if (state == PlayModeStateChange.ExitingPlayMode && keyboard != null) Cleanup();
            if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetBool("FC.Clues.Test", false))
            {
                SessionState.SetBool("FC.Clues.Test", false);
                string original = SessionState.GetString("FC.Clues.Scene", "");
                if (!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original);
            }
        };
    }
    [MenuItem("Tools/Frecuencia Cero/Validar cuatro pistas del almacén")]
    public static void Play()
    {
        Directory.CreateDirectory(Folder);
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().isDirty)
        { File.WriteAllText(Path.Combine(Folder, "Rechazado.txt"), "Play activo o escena con cambios sin guardar; no se interrumpe."); return; }
        SessionState.SetBool("FC.Clues.Test", true);
        SessionState.SetString("FC.Clues.Scene", SceneManager.GetActiveScene().path);
        EditorSceneManager.OpenScene("Assets/Scenes/Nivel02/N2_CabanaCocina.unity");
        EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
        EditorApplication.isPlaying = true;
    }
    static void Start()
    {
        report.Clear(); failures = 0; tasks.Clear(); deadline = EditorApplication.timeSinceStartup + 150;
        oldBackground = InputSystem.settings.backgroundBehavior; oldInput = InputSystem.settings.editorInputBehaviorInPlayMode;
        oldRunInBackground = Application.runInBackground; Application.runInBackground = true;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        keyboard = InputSystem.AddDevice<Keyboard>(); InputSystem.onBeforeUpdate += Inject;
        Application.logMessageReceived += ConsoleMessage;
        tasks.Push(Run());
    }
    static void ConsoleMessage(string text, string stack, LogType type)
    {
        if (type != LogType.Error && type != LogType.Exception) return;
        if (stack.Contains("UnityEditor.Search") || stack.Contains("Unity.AI.Toolkit") || stack.Contains("TutorialModalWindow")) return;
        Check(false, "Console: " + text + " " + stack);
    }
    static void Inject()
    {
        if (keyboard == null || InputState.currentUpdateType != InputUpdateType.Dynamic) return;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys)); keyboard.MakeCurrent();
    }
    static void Tick()
    {
        if (File.Exists(Path.Combine(Folder, "Run.txt")) && !EditorApplication.isCompiling && !EditorApplication.isUpdating)
        {
            File.Move(Path.Combine(Folder, "Run.txt"), Path.Combine(Folder, "Run_" + DateTime.UtcNow.Ticks + ".txt")); Play();
        }
        if (tasks.Count == 0 || !EditorApplication.isPlaying) return;
        EditorApplication.isPaused = false;
        EditorApplication.QueuePlayerLoopUpdate();
        try
        {
            if (EditorApplication.timeSinceStartup > deadline) throw new Exception("Timeout");
            var current = tasks.Peek();
            if (!current.MoveNext()) tasks.Pop();
            else if (current.Current is IEnumerator child) tasks.Push(child);
            if (tasks.Count == 0) Finish();
        }
        catch (Exception error) { failures++; report.Add("FAIL " + error); tasks.Clear(); Finish(); }
    }
    static void Check(bool ok, string message)
    {
        if (!ok) failures++;
        string line = (ok ? "PASS " : "FAIL ") + message; report.Add(line);
        File.AppendAllText(Path.Combine(Folder, "Progreso.txt"), line + "\n");
    }
    static IEnumerator Wait(float seconds) { double end = EditorApplication.timeSinceStartup + seconds; while (EditorApplication.timeSinceStartup < end) yield return null; }
    static IEnumerator Press(Key key) { keys = new[] { key }; yield return Wait(.12f); keys = Array.Empty<Key>(); yield return Wait(.15f); }
    static LeoMovement Leo => UnityEngine.Object.FindAnyObjectByType<LeoMovement>();
    static NarrativeDirector Director => UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();
    static void Warp(Vector2 position)
    {
        var b = Leo.GetComponent<Rigidbody2D>(); b.position = position; b.linearVelocity = Vector2.zero;
        Leo.transform.position = position; Physics2D.SyncTransforms();
    }
    static bool Free(Vector2 position)
    {
        var own = Leo.GetComponent<Collider2D>();
        foreach (var c in Physics2D.OverlapCapsuleAll(position + Vector2.up * .1f, new Vector2(.45f,.28f), CapsuleDirection2D.Horizontal,0))
            if (c != own && !c.isTrigger && c.enabled && !c.transform.IsChildOf(Leo.transform)) return false;
        return true;
    }
    static IEnumerator Load(string scene)
    {
        var operation = SceneManager.LoadSceneAsync(scene);
        while (!operation.isDone) yield return null;
        yield return Wait(.7f);
        Check(UnityEngine.Object.FindObjectsByType<AudioListener>().Count(a => a.enabled) == 1, "Listener único " + scene);
    }
    static IEnumerator Run()
    {
        RetenMission.ResetSession(); RetenTravel.Reset(); HudVisibility.ResetSession();
        Check(CabinClues.Count == 0 && RetenMission.Session.Chapters.ClueCount == 0, "Contadores iniciales 0/4");
        string[] rooms = { "Cocina", "Dormitorio", "Despacho", "Bano" };
        string[] names = { "PreparacionCocina", "BaulDormitorio", "MapaDespacho", "BotiquinPared" };
        for (int i = 0; i < 4; i++)
        {
            yield return Load("N2_Cabana" + rooms[i]);
            var target = UnityEngine.Object.FindObjectsByType<ForestDocument>().First(d => d.DocumentName == names[i]);
            var original = (Vector2)Leo.transform.position; var probe = new InteractionProbe(Leo.transform);
            Vector2? reachable = null; int routeLength = 0; float bestDistance = float.PositiveInfinity;
            for (float y = -.9f; y <= .3f; y += .15f)
            for (float x = -.9f; x <= .9f; x += .15f)
            {
                Vector2 p = target.InteractionPoint + new Vector2(x,y);
                if ((p-target.InteractionPoint).sqrMagnitude >= bestDistance) continue;
                if (!Free(p)) continue;
                Warp(p);
                if (!target.IsAvailable(probe)) continue;
                var nearest = UnityEngine.Object.FindObjectsByType<WorldInteraction>().Where(t => t.isActiveAndEnabled && t.IsAvailable(probe)).OrderBy(t => (t.InteractionPoint-probe.Position).sqrMagnitude).FirstOrDefault();
                if (nearest != target) continue;
                var route = ForestNavigation.Find(original,p,new Rect(-7,-5,14,10),Leo.GetComponent<Collider2D>());
                if (route.Count == 0) continue;
                reachable = p; routeLength = route.Count; bestDistance = (p-target.InteractionPoint).sqrMagnitude;
            }
            Check(reachable.HasValue, "Ruta física desde entrada hasta pista " + (i+1) + " " + rooms[i]);
            report.Add("LOCATION " + names[i] + " target=" + target.InteractionPoint + " approach=" + reachable + " routeNodes=" + routeLength);
            if (!reachable.HasValue) continue;
            Warp(reachable.Value); yield return Wait(.3f);
            var marker = target.GetComponent<CabinClueMarker>();
            Check(marker != null && marker.IsVisible, "Indicador visible antes de leer " + rooms[i]);
            Check(target.GetComponentsInChildren<UnityEngine.UI.Text>().Length == 0, "Sin etiquetas flotantes " + rooms[i]);
            Check(UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>().FocusTarget == target, "Foco y prompt E " + rooms[i]);
            ScreenCapture.CaptureScreenshot(Path.Combine(Folder, rooms[i] + ".png")); yield return Wait(.15f);
            yield return Press(Key.E);
            Check(Director.Document != null && Director.Document.name == names[i], "E abre documento correcto " + rooms[i]);
            Check(CabinClues.Count == i+1 && RetenMission.Session.Chapters.ClueCount == i+1, "Contadores sincronizados " + (i+1) + "/4");
            yield return Press(Key.E); yield return Wait(.2f);
            Check(!marker.IsVisible, "Pista recogida deja de anunciarse " + rooms[i]);
            Check(!CabinClues.TryRegister(names[i]) && CabinClues.Count == i+1, "Releer no duplica " + rooms[i]);
        }
        Check(CabinClues.Summary().Replace(" · ", "") == CabinClues.Code, "Cuatro documentos forman 4172");
        Check(RetenMission.Session.CurrentObjective.Contains("4/4"), "HUD conserva 4/4");
        yield return Load("N2_CabanaDespacho");
        Check(CabinClues.Count == 4 && RetenMission.Session.Chapters.ClueCount == 4, "Volver a habitación conserva pistas");
        var door = UnityEngine.Object.FindObjectsByType<CabinRoomDoor>().First(d => d.TargetScene.EndsWith("N2_CabanaAlmacen.unity"));
        Check(!door.CanEnter, "Almacén cerrado antes del código");
        door.Interact(Director); yield return Wait(.3f);
        Check(CodeEntryPanel.IsOpen, "Puerta abre panel real usado por esta versión");
        foreach (var key in new[] { Key.Digit4, Key.Digit1, Key.Digit7, Key.Digit2 }) yield return Press(key);
        yield return Press(Key.Enter); yield return Wait(.6f);
        Check(!CodeEntryPanel.IsOpen && door.CanEnter && RetenMission.Session.Chapters.StorageCodeSolved, "Código 4172 desbloquea y registra resolución");
        door.Interact(Director); yield return Wait(1.6f);
        Check(SceneManager.GetActiveScene().name == "N2_CabanaAlmacen", "Transición real al almacén");
        RetenMission.ResetSession(); Check(CabinClues.Count == 0 && RetenMission.Session.Chapters.ClueCount == 0, "Nueva sesión vuelve a 0/4");
        yield return Load("N2_CabanaAlmacen");
        yield return Wait(1.3f); // Allow the room's delayed entry dialogue before testing its ending card.
        for (int i=0;i<30 && Director.IsOpen;i++) yield return Press(Key.Enter);
        yield return Wait(.3f);
        string next = "Assets/Scenes/Nivel03/N3_Funicular.unity";
        Check(Application.CanStreamedLevelBeLoaded(next), "Capítulo III habilitado en Build");
        foreach (string name in new[] { "N3_Funicular", "N3_VagonA", "N3_VagonB", "N3_Llegada" })
            Check(Application.CanStreamedLevelBeLoaded(name), "Escena III disponible " + name);
        CabinChapterEnding.Begin(Leo.GetComponent<SurvivalPlayer>(), Director, null, null, null, next, "funicular_entrada");
        yield return Wait(9f);
        var ending = UnityEngine.Object.FindAnyObjectByType<CabinChapterEnding>();
        Check(ending != null && ending.GetComponentsInChildren<UnityEngine.UI.Button>().Any(b => b.name == "CONTINUAR"), "Tarjeta II conserva CONTINUAR");
        if (!Application.isBatchMode) ScreenCapture.CaptureScreenshot(Path.Combine(Folder, "CierreII.png"));
        yield return Press(Key.Enter);
        double timeout = EditorApplication.timeSinceStartup + 15;
        while (SceneManager.GetActiveScene().name != "N3_Funicular" && EditorApplication.timeSinceStartup < timeout) yield return null;
        Check(SceneManager.GetActiveScene().name == "N3_Funicular", "CONTINUAR de II carga III realmente");
        yield return Wait(1);
        if (!Application.isBatchMode) ScreenCapture.CaptureScreenshot(Path.Combine(Folder, "EntradaIII.png"));
    }
    static void Cleanup()
    {
        InputSystem.onBeforeUpdate -= Inject;
        Application.logMessageReceived -= ConsoleMessage;
        if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard); keyboard = null;
        InputSystem.settings.backgroundBehavior = oldBackground; InputSystem.settings.editorInputBehaviorInPlayMode = oldInput;
        Application.runInBackground = oldRunInBackground;
        keys = Array.Empty<Key>();
    }
    static void Finish()
    {
        report.Add("RESULT failures=" + failures); File.WriteAllLines(Path.Combine(Folder,"Resultado.txt"),report);
        Cleanup(); tasks.Clear(); EditorApplication.isPlaying = false;
    }
}
