using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Recipe Data")]
public class RecipeData : ScriptableObject
{
    public List<IngredientData> ingredients;
    public Sprite Icon;
    public int ScorePoints = 100;

    public bool IsCorrectRecipe(List<IngredientData> ings)
    {
        ings = ings.OrderBy(i => i.Name).ToList();
        return ingredients.SequenceEqual(ings);
    }

    private void OnValidate()
    {
        ingredients = ingredients.OrderBy(i => i.Name).ToList();
    }
}
