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

    //lo "suelta" del plato porque lo ha cogido
    public void DetachFromDish()
    {
        transform.SetParent(null);

    }

    //lo quita del plato porque ya se ha completado un pedido
    public void RemoveFromDish()
    {
        DetachFromDish();
        gameObject.SetActive(false);
    }
}
