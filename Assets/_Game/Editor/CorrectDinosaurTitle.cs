using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Corre uma vez no Editor e salva somente o texto do título na cena Game.
[InitializeOnLoad]
internal static class CorrectDinosaurTitle
{
    private const string ScenePath = "Assets/_Game/Scenes/Game.unity";
    private const string OldTitle = "NOT a running dinoursar";
    private const string CorrectTitle = "NOT a running dinosaur";
    private const string SessionKey = "ProjetoTreino.CorrectDinosaurTitle.Done";
    private const string HelperPath = "Assets/_Game/Editor/CorrectDinosaurTitle.cs";

    static CorrectDinosaurTitle()
    {
        EditorApplication.delayCall += Run;
    }

    private static void Run()
    {
        if (SessionState.GetBool(SessionKey, false)) return;
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            return;
        }

        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool openedHere = !scene.isLoaded;

        if (openedHere)
        {
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        }
        else if (scene.isDirty)
        {
            Debug.LogWarning("Correção do título adiada: a cena Game tem alterações não salvas.");
            return;
        }

        TMP_Text title = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.text == OldTitle)
                {
                    title = text;
                    break;
                }
            }

            if (title != null) break;
        }

        if (title == null)
        {
            Debug.LogWarning("Correção do título não aplicada: o texto antigo não foi encontrado na cena Game.");
            if (openedHere) EditorSceneManager.CloseScene(scene, true);
            return;
        }

        title.text = CorrectTitle;
        EditorUtility.SetDirty(title);
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene);

        if (openedHere) EditorSceneManager.CloseScene(scene, true);

        if (saved)
        {
            SessionState.SetBool(SessionKey, true);
            Debug.Log("Título corrigido para: " + CorrectTitle);
            EditorApplication.delayCall += RemoveHelper;
        }
        else
        {
            Debug.LogError("Não foi possível salvar a correção do título na cena Game.");
        }
    }

    private static void RemoveHelper()
    {
        AssetDatabase.DeleteAsset(HelperPath);
        if (AssetDatabase.IsValidFolder("Assets/_Game/Editor")
            && AssetDatabase.FindAssets(string.Empty, new[] { "Assets/_Game/Editor" }).Length == 0)
        {
            AssetDatabase.DeleteAsset("Assets/_Game/Editor");
        }
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredEditMode) return;
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        EditorApplication.delayCall += Run;
    }
}
