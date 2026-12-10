using System.Collections.Generic;
using UnityEngine;

public class KitchenCoordinator : MonoBehaviour
{
    [SerializeField] private RecipeManager recipeManager;
    [SerializeField] private OrderManager orderManager;
    [SerializeField] private Dish dish;
    [SerializeField] private Tray tray;

    private void Start()
    {
        orderManager.InitializeRecipes(recipeManager.AllRecipes);
        orderManager.GenerateOrder();
    }

    //se llama en el callback del plato de ingredientes cambiados para comprobar cada vez si se ha hecho alguna receta completa
    void CheckRecipes(List<Ingredient> ingredients)
    {
        RecipeObject recipeObj = recipeManager.TryGetRecipeObject(ingredients);

        if(recipeObj == null)
        {
            Debug.Log("No valid recipe found");
            return;
        }

        //coloca el objeto en el plato y al plato le asigna el objeto
        recipeObj.PlaceOnDish(dish);
        dish.CompleteRecipe(recipeObj);
    }


    //comprobar si el pedido está bien, se llama en el evento de tocar el timbre de la bandeja
    void CheckOrder(RecipeData recipeData, DrinkData drinkData)
    {
        Order orderToCheck = new Order(recipeData, drinkData);
        bool correctOrder = orderManager.IsCorrectOrder(orderToCheck);
        if (correctOrder == true)
        {
            Debug.Log("ORDER COMPLETED!!!");
            orderManager.CompleteOrder();
        }
        else
        {
            Debug.Log("Wrong order. Please check details");
        }
    }

    private void OnEnable()
    {
        //callbacks para distintas cosas
        dish.onIngredientsChanged += CheckRecipes;
        tray.OnBellPressed += CheckOrder;
    }

    private void OnDisable()
    {
        dish.onIngredientsChanged -= CheckRecipes;
        tray.OnBellPressed -= CheckOrder;
    }
}
