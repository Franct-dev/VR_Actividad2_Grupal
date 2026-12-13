using UnityEngine;

public class AutoCooker : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Ingredient ing))
        {
            TryCookIngredient(ing);
        }
    }

    void TryCookIngredient(Ingredient ing)
    {
        //ignorar si es una bebida
        if(ing is Drink)
        {
            return;
        }

        if(ing.Data.RequiresCooking == false)
        {
            Debug.Log($"{ing} does not require cooking");
            return;
        }

        if(ing.IsCooked() == true)
        {
            Debug.Log($"{ing} is already cooked");
            return;
        }

        ing.Cook();
    }
}
