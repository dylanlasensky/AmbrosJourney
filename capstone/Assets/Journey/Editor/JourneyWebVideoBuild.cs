// Copy the original videos into StreamingAssets after the web build finishes
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
// The web player needs file URLs to play the original MP4 videos
public sealed class JourneyWebVideoBuild : IPostprocessBuildWithReport
{
    public int callbackOrder=>100;
    public void OnPostprocessBuild(BuildReport report)
    {
        if(report.summary.platform!=BuildTarget.WebGL)return;
        string destination=Path.Combine(report.summary.outputPath,"StreamingAssets","JourneyVideos");
        Directory.CreateDirectory(destination);
        foreach(string name in new[]{"Intro","Outro"})
        {
            string source=Path.Combine("Assets","Journey","Resources","Journey",name+".mp4");
            if(!File.Exists(source))throw new BuildFailedException("Missing journey video: "+source);
            File.Copy(source,Path.Combine(destination,name+".mp4"),true);
        }
    }
}
#endif
