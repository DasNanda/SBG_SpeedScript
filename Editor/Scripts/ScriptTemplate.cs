using UnityEngine;

namespace SBG.SpeedScript
{
    [CreateAssetMenu(fileName = "ScriptTemplate", menuName = "SBG/SpeedScript/ScriptTemplate")]
    public class ScriptTemplate : ScriptableObject
    {
        public string DisplayName;
        [TextArea(5, 100)]
        public string Code;
    }
}
