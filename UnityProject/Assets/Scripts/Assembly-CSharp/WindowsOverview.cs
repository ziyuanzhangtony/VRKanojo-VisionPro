using System;
using UnityEngine.SceneManagement;

// A traversal shares scenes and input handlers with ordinary play.
public static class WindowsOverview
{
    static readonly int[] path={23,15,24,16,22,18,19,25,17,28,29,11,12,27};
    public static bool Contains(int i) => Array.IndexOf(path,i)>=0;
    public static string Name(int i) => System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
    public static string Next(int current,string mode)
    {
        int n=Array.IndexOf(path,current)+1;
        if(n<(mode=="hscene"?9:path.Length)) return Name(path[n]);
        UnityEngine.Debug.Log("PC_PLAY_DONE count="+n);
        return mode=="showcase"?"Ending":"Title";
    }
}
