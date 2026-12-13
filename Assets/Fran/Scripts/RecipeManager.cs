using UnityEngine;
using System.Collections.Generic;

public class RecipeManager : MonoBehaviour
{
    [SerializeField] private RecipeData[] allRecipes;
    [SerializeField] private RecipeObject[] recipeObjects;

    public RecipeData[] AllRecipes => allRecipes;
    
    //La fiesta del bucle for
    public RecipeObject TryGetRecipeObject(List<Ingredient> ingredients)
    {
        //Crear lista de Datos de ingrediente
        List<IngredientData> ingredientDatas = new List<IngredientData>();
        for (int i = 0; i < ingredients.Count; i++)
        {
            ingredientDatas.Add(ingredients[i].Data);
        }

        //comprobar si algún ingrediente requiere cocinado y lo está
        //foreach (var ingredient in ingredients)
        //{
        //    if(ingredient.Data.RequiresCooking == true && ingredient.IsCooked() == false)
        //    {
        //        Debug.Log($"Ingredient {ingredient} requires cooking");
        //        return null;
        //    }
        //}

        //Ver si alguna receta coincide
        RecipeData correctRecipe = null;
        for (int i = 0; i < allRecipes.Length; i++)
        {
            if (allRecipes[i].IsCorrectRecipe(ingredientDatas) == true)
            {
                correctRecipe = allRecipes[i];
                break;
            }
        }
        
        return GetObjectFromRecipe(correctRecipe);
    }

    //obtener un objeto a partir de los datos de receta
    private RecipeObject GetObjectFromRecipe(RecipeData recipeData)
    {
        if(recipeData == null)
        {
            return null;
        }

        for (int i = 0; i < recipeObjects.Length; i++)
        {
            if (recipeObjects[i].Data == recipeData)
            {
                return recipeObjects[i];
            }
        }

        return null;
    }
}
