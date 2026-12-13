using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Dish : MonoBehaviour
{
    [SerializeField] private List<Ingredient> ingredients = new();

    [SerializeField] private RecipeObject completedRecipeObject;

    public Transform PlacePoint;

    public event Action<List<Ingredient>> onIngredientsChanged;

    //para poder leer los datos de la receta completada desde otros scripts
    public RecipeData Data => completedRecipeObject.Data;

    //añade un ingrediente, lo coloca en su sitio y llama al evento
    public void AddIngredient(Ingredient ing)
    {
        ingredients.Add(ing);

        ing.PlaceOnDish(this);

        onIngredientsChanged?.Invoke(new List<Ingredient>(ingredients));

        Debug.Log($"Ingredient {ing.Data.Name} added to dish");
    }

    //quita un ingrediente y llama al evento
    public void RemoveIngredient(Ingredient ing)
    {
        if (ingredients.Contains(ing) == false)
        {
            return;
        }

        ingredients.Remove(ing);

        onIngredientsChanged?.Invoke(new List<Ingredient>(ingredients));

        Debug.Log($"Ingredient {ing.Data.Name} removed from dish");
    }

    //para comprobar las distintas condiciones que permiten añadir un ingrediente o no
    bool CanAddIngredient(Ingredient ing)
    {
        //no puede añadirse si ya tiene una receta completa o si el ingrediente está repetido

        if(completedRecipeObject != null)
        {
            return false;
        }

        //si es una bebida, no puede añadirse
        if(ing is Drink)
        {
            return false;
        }

        if (ingredients.Contains(ing) == true)
        {
            return false;
        }

        //comprueba si el ingrediente debe estar cocinado y si lo está
        if (ing.Data && ing.Data.RequiresCooking == true && ing.IsCooked() == false)
        {
            Debug.Log($"Ingredient {ing} requires cooking");
            return false;
        }

        //comprueba si ya hay algún ingrediente de ese tipo, es la hostia de cómodo
        return !ingredients.Any(i => i.Data.Type == ing.Data.Type);
    }

    //intenta añadir un ingrediente
    void TryAddIngredient(Ingredient ingredient)
    {
        if(CanAddIngredient(ingredient) == false)
        {
            Debug.Log("Could not add ingredient");
            return;
        }

        AddIngredient(ingredient);
    }

    //completa la receta del plato, añade su objeto y limpia los ingredientes de la lista
    public void CompleteRecipe(RecipeObject recipeObj)
    {
        //quita los ingredientes del plato
        ClearIngredients();

        //añade el objeto de la receta al platico
        AddRecipeObject(recipeObj);
    }

    //se asigna el objeto y lo coloca
    void AddRecipeObject(RecipeObject recipeObj)
    {
        completedRecipeObject = recipeObj;
        completedRecipeObject.PlaceOnDish(this);
    }

    //se llama al completar el pedido para "limpiar" el plato de lo que tuviera encima
    public void ClearDish()
    {
        completedRecipeObject.RemoveFromDish();
        completedRecipeObject = null;
    }

    //quita todos los ingredientes del plato cuando se han usado para formar una receta
    void ClearIngredients()
    {
        foreach (Ingredient ing in ingredients)
        {
            ing.RemoveFromDish();
            ing.gameObject.SetActive(false);
        }
        ingredients.Clear();
    }

    //detecta si se acercan ingredientes al plato
    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Ingredient ingredient))
        {
            TryAddIngredient(ingredient);
        }
        //por si se sacara un objeto completo y se acercara al plato otra vez
        if (other.TryGetComponent(out RecipeObject recipeObj))
        {
            AddRecipeObject(recipeObj);
        }
    }

    //detecta si se han sacado del plato ingredientes o la receta completa
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Ingredient ingredient))
        {
            RemoveIngredient(ingredient);
        }
        if(other.TryGetComponent(out RecipeObject recipeObj))
        {
            //lo suelta para que pueda usarse como objeto aparte
            completedRecipeObject.DetachFromDish();
            completedRecipeObject = null;
        }
    }
}
