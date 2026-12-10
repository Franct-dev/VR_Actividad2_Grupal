using UnityEngine;

public class RecipeObject : MonoBehaviour
{
    [SerializeField] private RecipeData ingredientData;

    public RecipeData Data => ingredientData;

    public void PlaceOnDish(Dish dish)
    {
        //auto actívate payaso, que puedes hacerlo, no me seas mierdaseca
        gameObject.SetActive(true);
        transform.position = dish.transform.position + Vector3.up * 0.5f;
        transform.SetParent(dish.transform);
    }

    public void DetachFromDish()
    {
        transform.SetParent(null);
        gameObject.SetActive(false);
    }
}
