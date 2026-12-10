using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Recipe Data")]
public class RecipeData : ScriptableObject
{
    public List<IngredientData> ingredients;
    public Sprite Icon;

    public bool IsCorrectRecipe(List<IngredientData> ing)
    {
        ing = ing.OrderBy(i => i.Name).ToList();
        return ingredients.SequenceEqual(ing);
    }

    private void OnValidate()
    {
        ingredients = ingredients.OrderBy(i => i.Name).ToList();
    }
}
