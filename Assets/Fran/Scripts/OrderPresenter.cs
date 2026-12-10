using UnityEngine;
using UnityEngine.UI;

public class OrderPresenter : MonoBehaviour
{
    [SerializeField] private OrderManager orderManager;
    [SerializeField] private Image recipeIconImg, drinkIconImg;

    void DisplayOrder(Order order)
    {
        recipeIconImg.sprite = order.Recipe.Icon;
        drinkIconImg.sprite = order.Drink.Icon;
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
