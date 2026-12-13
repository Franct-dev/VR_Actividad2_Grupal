using System.Collections.Generic;
using UnityEngine;

public class KitchenCoordinator : MonoBehaviour
{
    [SerializeField] private RecipeManager recipeManager;
    [SerializeField] private OrderManager orderManager;
    [SerializeField] private Dish dish;
    [SerializeField] private Tray tray;

    [SerializeField] private ResetableObject[] resetables;

    private void Start()
    {
        orderManager.InitializeRecipes(recipeManager.AllRecipes);
        orderManager.GenerateOrder();

        //busca todos los ResetableObject que haya en la escena, aunque estén desactivados
        resetables = FindObjectsByType<ResetableObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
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

        //asigna el objeto completo de la receta al plato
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

            //aprovechar este momento para cosas que puede gestionar este script cuando se completa un pedido, así no se añaden mil cosas al evento innecesariamente
            CompleteOrder();

            //ahora sí, llamar al eventico
            orderManager.CompleteOrder();
        }
        else
        {
            Debug.Log("Wrong order. Please check details");
        }
    }

    //todo lo que tiene que hacer que no sea llamar al evento del OrderManager
    void CompleteOrder()
    {
        //limpiar el platico
        dish.ClearDish();
        //limpiar la bandejica
        tray.Clear();
        //resetear todos los objetos reseteables, todo el mundo a su puta casa
        for (int i = 0; i < resetables.Length; i++)
        {
            resetables[i].ResetObject();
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
