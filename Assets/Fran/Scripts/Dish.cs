using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Dish : MonoBehaviour
{
    [SerializeField] private List<Ingredient> ingredients = new();

    public event Action<List<Ingredient>> onIngredientsChanged;

    private RecipeObject completedRecipeObject;

    //para poder leer los datos de la receta completada desde otros scripts
    public RecipeData Data => completedRecipeObject.Data;

    //añade un ingrediente, lo coloca en su sitio y llama al evento
    public void AddIngredient(Ingredient ing)
    {
        ingredients.Add(ing);

        onIngredientsChanged?.Invoke(new List<Ingredient>(ingredients));

        ing.PlaceOnDish(this);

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

        if (ingredients.Contains(ing) == true)
        {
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
        for (int i = 0; i < ingredients.Count; i++)
        {
            ingredients[i].gameObject.SetActive(false);
        }

        ingredients.Clear();
        //añade el objeto de la receta al platico
        AddRecipeObject(recipeObj);
    }
    void AddRecipeObject(RecipeObject recipeObj)
    {
        completedRecipeObject = recipeObj;
    }

    //se llama al completar el pedido para "limpiar" el plato de lo que tuviera encima
    public void ClearDish()
    {
        completedRecipeObject.DetachFromDish();
        completedRecipeObject = null;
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
            completedRecipeObject = null;
        }
    }
}
