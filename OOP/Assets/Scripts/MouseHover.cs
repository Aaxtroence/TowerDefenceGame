using UnityEngine;

public class MouseHover : MonoBehaviour
{
    private IHoverable currentTarget;

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);

        RaycastHit2D hit = Physics2D.Raycast(mousePos2D, Vector2.zero);

        if (hit.collider != null)
        {
            IHoverable hoverable = hit.collider.GetComponent<IHoverable>();
            if (hoverable != null)
            {
                if (currentTarget != hoverable)
                {
                    currentTarget = hoverable;
                    EnemyHoverUI.Instance.Show(currentTarget);
                }

                EnemyHoverUI.Instance.UpdateUI(currentTarget);
                return;
            }
        }

        currentTarget = null;
        EnemyHoverUI.Instance.Hide();
    }
}
