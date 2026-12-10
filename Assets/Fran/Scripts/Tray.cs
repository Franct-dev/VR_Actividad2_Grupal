using UnityEngine;

public class Tray : MonoBehaviour
{
    [SerializeField] private Dish currentDish;
    [SerializeField] private Drink currentDrink;
    [SerializeField] private Transform dishPlacePosition, drinkPlacePosition;

    public event System.Action<RecipeData, DrinkData> OnBellPressed;

    #region AÑADIR Y QUITAR COSAS

    void TryPlaceDish(Dish dish)
    {
        if (currentDish != null) return;

        currentDish = dish;
        currentDish.transform.position = dishPlacePosition.position;
    }

    void TryPlaceDrink(Drink drink)
    {
        if (currentDrink != null) return;

        currentDrink = drink;
        currentDrink.transform.position = drinkPlacePosition.position;
    }

    void TryRemoveDish(Dish dish)
    {
        if (dish == null) return;

        if (dish == currentDish)
        {
            currentDish = null;
        }
    }

    void TryRemoveDrink(Drink drink)
    {
        if (drink == null) return;

        if (drink == currentDrink)
        {
            currentDrink = null;
        }
    }

    //comprueba si se añade un plato o una bebida
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Dish dish))
        {
            TryPlaceDish(dish);
        }
        if (other.TryGetComponent(out Drink drink))
        {
            TryPlaceDrink(drink);
        }
    }

    //comprueba si se quita el plato o la bebida
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Dish dish))
        {
            TryRemoveDish(dish);
        }
        if (other.TryGetComponent(out Drink drink))
        {
            TryRemoveDrink(drink);
        }
    }

    #endregion

    //se llama al pulsar el timbresito, ding ding ding tocadita de pelotas
    public void RingBell()
    {
        if(currentDish == null || currentDrink == null)
        {
            Debug.Log("Order is not complete");
            return;
        }

        OnBellPressed?.Invoke(currentDish.Data, currentDrink.Data);
    }
}
