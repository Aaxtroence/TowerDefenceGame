using UnityEngine;

public class TowerClick : MonoBehaviour
{
    private ISelectable selectable;

    private void Awake()
    {
        selectable = GetComponent<ISelectable>();
    }

    private void OnMouseDown()
    {
        if (selectable != null)
        {
            selectable.OnSelect();
        }
    }
}
