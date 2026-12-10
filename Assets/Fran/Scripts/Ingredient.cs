using UnityEngine;

public class Ingredient : MonoBehaviour
{
    [SerializeField] private IngredientData ingredientData;

    public IngredientData Data => ingredientData;

    public void PlaceOnDish(Dish dish)
    {
        transform.position = dish.transform.position + Vector3.up * 0.5f;
    }
}
