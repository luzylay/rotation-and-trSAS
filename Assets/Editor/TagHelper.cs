using UnityEditor;
using UnityEngine;
using System.Reflection;

public static class TagHelper
{
    public static void AddTagIfNotExists(string tag)
    {
        if (tag == "Untagged" || tag == "Respawn" || tag == "Finish" || tag == "EditorOnly" || tag == "MainCamera" || tag == "Player" || tag == "GameController") return;
        
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        bool found = false;
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
            if (t.stringValue.Equals(tag)) { found = true; break; }
        }
        if (!found)
        {
            tagsProp.InsertArrayElementAtIndex(0);
            SerializedProperty n = tagsProp.GetArrayElementAtIndex(0);
            n.stringValue = tag;
            tagManager.ApplyModifiedProperties();
        }
    }
    public static void CleanUpDefaultTags()
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        
        string[] defaultTags = new string[] { "Untagged", "Respawn", "Finish", "EditorOnly", "MainCamera", "Player", "GameController" };
        
        bool modified = false;
        for (int i = tagsProp.arraySize - 1; i >= 0; i--)
        {
            SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
            foreach (string defaultTag in defaultTags)
            {
                if (t.stringValue.Equals(defaultTag))
                {
                    tagsProp.DeleteArrayElementAtIndex(i);
                    modified = true;
                    break;
                }
            }
        }
        
        if (modified)
        {
            tagManager.ApplyModifiedProperties();
            Debug.Log("Cleaned up default tags from TagManager.");
        }
    }
}
