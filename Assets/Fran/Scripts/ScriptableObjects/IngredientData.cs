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
}
