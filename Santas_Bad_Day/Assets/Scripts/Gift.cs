using UnityEngine;

public enum GiftRarity
{
    Common, 
    Rare,   
    Golden  
}

public class Gift : MonoBehaviour
{
    public GiftRarity Rarity { get; private set; }
    public int Points { get; private set; }

    public void Setup(GiftRarity rarity, int points, Color color)
    {
        Rarity = rarity;
        Points = points;

        if (TryGetComponent(out SpriteRenderer sr))
        {
            sr.color = color;
        }
    }
}