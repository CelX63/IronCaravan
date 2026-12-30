using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Runtime
{
    internal static class SelectableExtensions
    {
        public static bool IsBlocked(this Selectable selectable) => selectable != null && !selectable.IsInteractable();

        public static void SelectIfNothingIs(this Selectable selectable)
        {
            if (EventSystem.current.currentSelectedGameObject == null)
                selectable.Select();
        }
    }
}
