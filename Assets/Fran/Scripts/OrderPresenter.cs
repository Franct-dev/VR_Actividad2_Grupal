using UnityEngine;
using UnityEngine.UI;

public class OrderPresenter : MonoBehaviour
{
    [SerializeField] private OrderManager orderManager;
    [SerializeField] private SpriteRenderer recipeIcon, drinkIcon;

    void DisplayOrder(Order order)
    {
        recipeIcon.sprite = order.Recipe.Icon;
        drinkIcon.sprite = order.Drink.Icon;
    }

    private void OnEnable()
    {
        orderManager.OnOrderGenerated += DisplayOrder;
    }

    private void OnDisable()
    {
        orderManager.OnOrderGenerated -= DisplayOrder;
    }

}
