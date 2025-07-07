using UnityEngine;

public abstract class Card : ScriptableObject
{
    public string cardName;
    public Sprite icon;
    public bool requiresTarget = true;
    public string description;
    public int baseCost;

    public virtual bool Activate(GameManager gameManager, Player currentPlayer, int targetRow, int targetCol) { return false; }

    public virtual bool Activate(GameManager gameManager, Player currentPlayer) { return false; }
}
