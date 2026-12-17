using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
public static class VerifyChapterToolboxes
{
    [MenuItem("Omission/Validate FirstChapter Toolboxes")]
    public static void Run()
    {
        var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/FirstChapter.unity");
        try { Check(scene.GetRootGameObjects()); }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
    static void Check(GameObject[] roots)
    {
        var doors = roots.SelectMany(r => r.GetComponentsInChildren<ToolboxDoor>()).ToArray();
        var player = roots.SelectMany(r => r.GetComponentsInChildren<PlayerInteractor>()).Single();
        var keys = roots.SelectMany(r => r.GetComponentsInChildren<KeyPickup>()).ToArray();
        if (doors.Length != 5 || keys.Length != 4) throw new System.Exception("Counts");
        foreach (var door in doors)
        {
            var data = new SerializedObject(door);
            var id = data.FindProperty("doorLock.requiredKeyId").stringValue;
            var key = keys.Single(k => new SerializedObject(k).FindProperty("keyId").stringValue == id);
            if (!key.GetComponent<Collider>() || door.GetComponentsInChildren<Collider>().Length != 2) throw new System.Exception("Collider");
            foreach (var field in new[]{"firstPanel","secondPanel"})
                if (!data.FindProperty(field).objectReferenceValue) throw new System.Exception(field);
            var gate = (KeyLock)typeof(ToolboxDoor).GetField("doorLock", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(door);
            if (gate.TryUnlock(player.gameObject)) throw new System.Exception("Unlocked early");
            Debug.Log("Checked gate " + door.name + " " + id);
        }
        foreach (var door in doors)
        {
            var gate = (KeyLock)typeof(ToolboxDoor).GetField("doorLock", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(door);
            if (!player.HasKey(gate.requiredKeyId)) player.AddKey(gate.requiredKeyId);
            if (!gate.TryUnlock(player.gameObject) || !player.HasKey(gate.requiredKeyId)) throw new System.Exception("Key reuse");
        }
        Debug.Log("Chapter toolbox checks passed");
    }
}
