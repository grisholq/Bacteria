using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Shared uGUI keyboard focus handling for runtime-built canvases.</summary>
public static class UIKeyboardNavigation
{
    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
    }

    public static void Prepare(Transform root, Selectable first)
    {
        EnsureEventSystem();
        if (root == null) return;

        Selectable[] selectables = root.GetComponentsInChildren<Selectable>(true);
        foreach (Selectable selectable in selectables)
        {
            Navigation nav = selectable.navigation;
            nav.mode = Navigation.Mode.Automatic;
            selectable.navigation = nav;
        }

        if (first != null) EventSystem.current.SetSelectedGameObject(first.gameObject);
    }

    public static bool Cycle(Transform root)
    {
        if (EventSystem.current == null || root == null || !Input.GetKeyDown(KeyCode.Tab)) return false;

        Selectable[] selectables = root.GetComponentsInChildren<Selectable>(true);
        if (selectables.Length == 0) return false;

        int current = -1;
        for (int i = 0; i < selectables.Length; i++)
        {
            if (selectables[i].gameObject == EventSystem.current.currentSelectedGameObject)
            {
                current = i;
                break;
            }
        }

        int step = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? -1 : 1;
        for (int i = 0; i < selectables.Length; i++)
        {
            current = (current + step + selectables.Length) % selectables.Length;
            Selectable selectable = selectables[current];
            if (selectable.interactable && selectable.gameObject.activeInHierarchy)
            {
                EventSystem.current.SetSelectedGameObject(selectable.gameObject);
                return true;
            }
        }
        return false;
    }
}
