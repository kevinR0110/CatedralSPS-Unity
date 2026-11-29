using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

// Herramientas del menu "Catedral > Optimizar" para no marcar objeto por objeto.
// Funcionan sobre los objetos seleccionados en la Hierarchy y todos sus hijos.
public static class OptimizacionCatedral
{
    [MenuItem("Catedral/Optimizar/1. Marcar Batching Static (seleccion)")]
    static void MarcarBatchingStatic()
    {
        int marcados = AplicarFlags(StaticEditorFlags.BatchingStatic, "Marcar Batching Static");
        Debug.Log("Batching Static: " + marcados + " objetos marcados.");
    }

    [MenuItem("Catedral/Optimizar/2. Quitar sombras proyectadas (seleccion)")]
    static void QuitarSombras()
    {
        int cambiados = 0;
        foreach (GameObject raiz in Selection.gameObjects)
        {
            if (EditorUtility.IsPersistent(raiz)) continue;   // ignora assets del Project

            foreach (MeshRenderer r in raiz.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.shadowCastingMode == ShadowCastingMode.Off) continue;

                Undo.RecordObject(r, "Quitar sombras proyectadas");
                r.shadowCastingMode = ShadowCastingMode.Off;
                if (PrefabUtility.IsPartOfPrefabInstance(r))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(r);
                cambiados++;
            }
        }
        Debug.Log("Sombras proyectadas desactivadas en " + cambiados + " objetos.");
    }

    [MenuItem("Catedral/Optimizar/3. Marcar Occluder y Occludee (seleccion)")]
    static void MarcarOclusion()
    {
        int marcados = AplicarFlags(StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic,
                                    "Marcar oclusion");
        Debug.Log("Oclusion: " + marcados + " objetos marcados.");
    }

    // Agrega los flags a todos los objetos con malla estable dentro de la seleccion
    static int AplicarFlags(StaticEditorFlags nuevos, string nombreUndo)
    {
        int marcados = 0;
        foreach (GameObject raiz in Selection.gameObjects)
        {
            if (EditorUtility.IsPersistent(raiz)) continue;

            foreach (Transform t in raiz.GetComponentsInChildren<Transform>(true))
            {
                GameObject go = t.gameObject;
                if (!EsMallaEstable(go)) continue;

                StaticEditorFlags actuales = GameObjectUtility.GetStaticEditorFlags(go);
                if ((actuales & nuevos) == nuevos) continue;   // ya los tiene

                Undo.RecordObject(go, nombreUndo);
                GameObjectUtility.SetStaticEditorFlags(go, actuales | nuevos);
                if (PrefabUtility.IsPartOfPrefabInstance(go))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(go);
                marcados++;
            }
        }
        return marcados;
    }

    // Un objeto es "estable" si tiene MeshRenderer y su malla NO se genera por codigo.
    // Los domos (Hemisferio) y los hexagonos (PrismaRegular) se regeneran al iniciar,
    // y eso no es compatible con el static batching.
    static bool EsMallaEstable(GameObject go)
    {
        if (go.GetComponent<MeshRenderer>() == null) return false;
        if (go.GetComponent<Hemisferio>() != null) return false;
        if (go.GetComponent<PrismaRegular>() != null) return false;
        return true;
    }
}