// Set up the Spring prototype the first time it opens in the editor
using System.IO;
using UnityEditor;
[InitializeOnLoad]
public static class SpringFirstOpen
{
    static SpringFirstOpen()
    {
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists("Assets/Scenes/Spring.unity") && !EditorApplication.isPlayingOrWillChangePlaymode)
                SpringSceneBuilder.Build();
        };
    }
}
