using UnityEngine;
using UnityEditor;
using System.Linq;

public class BuildSettingsManager
{
    public static void Execute()
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        string[] requiredScenes = { "Assets/Scenes/MenuScene.unity", "Assets/Scenes/GameScene.unity", "Assets/Scenes/GameOverScene.unity" };
        bool changed = false;

        foreach (var scenePath in requiredScenes)
        {
            if (!scenes.Any(s => s.path == scenePath))
            {
                scenes.Add(new EditorBuildSettingsScene(scenePath, true));
                Debug.Log($"Added {scenePath} to Build Settings.");
                changed = true;
            }
        }

        if (changed)
        {
            EditorBuildSettings.scenes = scenes.ToArray();
        }
        else
        {
            Debug.Log("All scenes already in Build Settings.");
        }
    }
}
