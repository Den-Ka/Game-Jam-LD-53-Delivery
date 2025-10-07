
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[CustomPropertyDrawer(typeof(ResourcesEvent))]
internal class ResourcesEventDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        float width = position.width / 5f;
        position.width = width * 2;
        EditorGUI.PropertyField(position, property.FindPropertyRelative("Stock"), GUIContent.none);

        position.x += width * 2;
        EditorGUI.PropertyField(position, property.FindPropertyRelative("Type"), GUIContent.none);

        position.x += width * 2;
        position.width = width;
        EditorGUI.PropertyField(position, property.FindPropertyRelative("Change"), GUIContent.none);

        EditorGUI.EndProperty();
    }
}
