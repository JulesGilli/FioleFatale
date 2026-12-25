using UnityEditor;

public static class Build
{
    [MenuItem("Fiole/Construire pour Windows")]
    static void Windows()
    {
        BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, "Builds/Windows/FioleFatale.exe", BuildTarget.StandaloneWindows64, BuildOptions.ShowBuiltPlayer);
    }
}
