using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Drink Data")]
public class DrinkData : ScriptableObject
{
    public string Name = "Drink";
    public Sprite Icon;
    public int ScorePoints = 20;
}
