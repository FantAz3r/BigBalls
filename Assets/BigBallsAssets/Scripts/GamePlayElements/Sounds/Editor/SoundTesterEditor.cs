#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SoundTester))]
public class SoundTesterEditor : Editor
{
    public override void OnInspectorGUI ()
    {
        DrawDefaultInspector();

        var tester = (SoundTester) target;

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Тест звука", EditorStyles.boldLabel);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("▶ Play", GUILayout.Height(28)))
                tester.Play();

            if (GUILayout.Button("▶ Play Random Pitch", GUILayout.Height(28)))
                tester.PlayRandomPitch();

            if (GUILayout.Button("■ Stop", GUILayout.Height(28)))
                tester.Stop();
        }
    }
}
#endif