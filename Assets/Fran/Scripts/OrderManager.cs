
using UnityEngine;
using System.Collections.Generic;
using System;

[Serializable]
public struct Order : IEquatable<Order>
{
    public RecipeData Recipe;
    public DrinkData Drink;

    public Order(RecipeData recipe, DrinkData drink)
    {
        Recipe = recipe;
        Drink = drink;
    }

    //magia ChatGPTesca para que se pueda comprobar si dos Order son iguales... la que he liado para esa pedazo de mierda

    public bool Equals(Order other)
    {
        return Recipe == other.Recipe && Drink == other.Drink;
    }

    public override bool Equals(object obj)
    {
        return obj is Order other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Recipe, Drink);
    }

    public static bool operator ==(Order left, Order right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Order left, Order right)
    {
        return !left.Equals(right);
    }
}

public class OrderManager : MonoBehaviour
{
    [SerializeField] private Order currentOrder;

    [SerializeField] private RecipeData[] allRecipes;
    [SerializeField] private DrinkData[] allDrinks;

    public event Action<Order> OnOrderGenerated;
    public event Action<Order> OnOrderCompleted;

    //para que los tres primeros pedidos sean una receta de cada tipo en orden, los demás ya aleatorios
    private int orderCount;

    //inicializa la lista de recetas que hay en el RecipeManager (lo hace el Coordinator)
    public void InitializeRecipes(RecipeData[] recipes)
    {
        allRecipes = (RecipeData[])recipes.Clone();
    }

    //genera un pedido aleatorio
    public void GenerateOrder()
    {
        RecipeData randomRecipe = allRecipes[UnityEngine.Random.Range(0, allRecipes.Length)];
        DrinkData randomDrink = allDrinks[UnityEngine.Random.Range(0, allDrinks.Length)];
        
        //garantizar los tres primeros pedidos con cada tipo de receta en orden
        if(orderCount <= 2)
        {
            randomRecipe = allRecipes[orderCount];
        }

        orderCount++;

        currentOrder = new Order(randomRecipe, randomDrink);
        NotifyOrder();
    }

    //ejecuta el evento de que se ha generado un pedido y pasa su info
    void NotifyOrder()
    {
        OnOrderGenerated?.Invoke(currentOrder);
        Debug.Log($"Generated order with recipe {currentOrder.Recipe} and drink {currentOrder.Drink}");
    }

    //para comprobar si los pedidos coinciden
    public bool IsCorrectOrder(Order order)
    {
        return order == currentOrder;
    }

    //para cuando se completa un pedido
    public void CompleteOrder()
    {
        OnOrderCompleted?.Invoke(currentOrder);
        GenerateOrder();
    }
}