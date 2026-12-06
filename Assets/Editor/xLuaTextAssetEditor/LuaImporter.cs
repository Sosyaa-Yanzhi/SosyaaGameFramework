using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.AssetImporters;

#if UNITY_EDITOR
[ScriptedImporter(1 , "lua")]
public class LuaImporter : ScriptedImporter
{
    public override void OnImportAsset(AssetImportContext ctx)
    {
        string text = System.IO.File.ReadAllText(ctx.assetPath);
        var textAsset = new TextAsset(text);
        ctx.AddObjectToAsset("main" , textAsset);
        ctx.SetMainObject(textAsset);
    }
}
#endif
