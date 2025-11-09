using System.IO;
using UnityEditor;
using UnityEngine;

public class RougeLoad : EditorWindow {
    public static string _path;
    public static AssetBundle _bundle;
    public static GameObject _object;
    [MenuItem("Assets/RougeLoad/Load Avatar", true)]
    public static bool RougeLoadValidator()
    {
        _path = AssetDatabase.GetAssetPath(Selection.activeObject);
        return Path.GetExtension(_path) == ".vrca";
    }
    [MenuItem("Assets/RougeLoad/Load Avatar")]
    public static void RougeLoadAvatar()
    {
        if (_bundle)
        {
            _bundle.Unload(true);
            Destroy(_object);
        }
        _bundle = AssetBundle.LoadFromFile(_path);
        foreach(Object obj in _bundle.LoadAllAssets())
        {
            //avatar files only have one asset exposed and that is the avatar prefab
            _object = (GameObject)Instantiate(obj);
            GameObject obj2 = new GameObject();
        }
    }

    
}