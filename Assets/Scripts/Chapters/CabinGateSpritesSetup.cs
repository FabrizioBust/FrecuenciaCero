using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEngine;

// Enlaza automáticamente los sprites de la compuerta (atlas "interior") con el juego.
[InitializeOnLoad]
public static class CabinGateSpritesSetup
{
    const string Folder = "Assets/Resources/FrecuenciaCero";
    const string HolderPath = Folder + "/CabinGateSprites.asset";
    const string ClosedName = "Puerta_Acerradero_3", OpenName = "Puerta_Acerradero_Abierta_4";

    static CabinGateSpritesSetup() { EditorApplication.delayCall += Run; }

    [MenuItem("Frecuencia Cero/Capítulo II/Enlazar arte de la compuerta")]
    static void Manual() { Run(); }

    static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var holder = AssetDatabase.LoadAssetAtPath<CabinGateSprites>(HolderPath);
        if (holder != null && holder.closed != null && holder.open != null) return;
        Sprite closed = Find(ClosedName), open = Find(OpenName);
        if (closed == null || open == null)
        {
            Debug.LogWarning("Compuerta: no encuentro los sprites " + ClosedName + " y " + OpenName + ". Importa interior.png (con su .meta) al proyecto.");
            return;
        }
        Directory.CreateDirectory(Folder);
        if (holder == null)
        {
            holder = ScriptableObject.CreateInstance<CabinGateSprites>();
            AssetDatabase.CreateAsset(holder, HolderPath);
        }
        holder.closed = closed; holder.open = open;
        EditorUtility.SetDirty(holder);
        AssetDatabase.SaveAssets();
        Debug.Log("Compuerta: arte enlazado (" + ClosedName + " / " + OpenName + ").");
    }

    static Sprite Find(string name)
    {
        var guids = AssetDatabase.FindAssets(name).Concat(AssetDatabase.FindAssets("t:Sprite " + name))
            .Concat(AssetDatabase.FindAssets("interior t:Texture2D")).Distinct().ToList();
        Sprite found = Search(guids, name);
        if (found != null) return found;
        return Search(AssetDatabase.FindAssets("t:Texture2D").ToList(), name);
    }

    static Sprite Search(System.Collections.Generic.List<string> guids, string name)
    {
        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".png")) continue;
            foreach (var sprite in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>())
                if (sprite.name == name) return sprite;
        }
        return null;
    }
}
