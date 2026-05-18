using UnityEngine;
using UnityEditor;

namespace SBG.SpeedScript
{
	[CustomEditor(typeof(ScriptTemplate))]
	public class ScriptTemplateInspector: UnityEditor.Editor
	{
		bool explanationDropdown = false;

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();

			explanationDropdown = EditorGUILayout.Foldout(explanationDropdown, "Keyword Exlpanations", true);
			if (!explanationDropdown) return;

			EditorGUI.indentLevel++;
			EditorGUILayout.HelpBox(
				"You can use keywords in the template to insert strings:\n" +
				"$NAMESPACE for the namespace.\n" +
                "$SCRIPTNAME for the name of the script/file name.\n" +
                "$DEFAULTMENU for the default context menu defined in the settings.\n\n" +
				"You can edit a keyword's value by using $KEYWORD-\"SomeEnding\". " +
				"This will check if that keyword's value ends with the given string and then trim that ending away. " +
				"Pipes '|' can be used to check for alternative endings. This functionality only exists to " +
                "make Custom Inspectors work by using $SCRIPTNAME-\"Inspector\"|\"Editor\", so that the naming " +
				"is generated correctly, but maybe there are more uses for it in your project.",
				MessageType.None);
			EditorGUI.indentLevel--;
		}
	}
}