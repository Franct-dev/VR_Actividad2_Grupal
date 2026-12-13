using UnityEngine;


public enum IngredientType
{
    Bread, Meat
}

[CreateAssetMenu(menuName = "ScriptableObjects/IngredientData")]
public class IngredientData : ScriptableObject
{
    public string Name = "Ingredient";
    public IngredientType Type;
    public bool RequiresCooking = false;
    public Material CookedMaterial;


    public bool CanBeCooked()
    {
        return Type != IngredientType.Bread;
    }
}
