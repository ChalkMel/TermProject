using System;
using UnityEngine;

namespace Tutorial
{
    [Serializable]
    public class TutorialStep
    {
        [TextArea(2, 6)] public string Message = "";
        public TutorialTargetType TargetType = TutorialTargetType.None;
        public RectTransform UiTarget;
        public Transform WorldTarget;
        public float Padding = 12f;
        
        public bool PauseTime = false;

        public TutorialConditionType Condition = TutorialConditionType.ClickAnywhere;
        public float Delay = 1f;

        public TutorialActionType OnEnter = TutorialActionType.None;
        public int ActionParam = 0;
    }
}