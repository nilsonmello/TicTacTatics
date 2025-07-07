using UnityEngine;

[CreateAssetMenu(menuName = "RebuildCard")]
public class RebuildCard : Card
{
    public RebuildCard()
    {
        requiresTarget = true;
    }

    public override bool Activate(GameManager gameManager, Player currentPlayer, int row, int col)
    {
        if (!gameManager.CanPlay()) return false;

        if (!gameManager.IsSlotDestroyed(row, col))
        {
            Debug.Log("Esse slot não está destruído.");
            return false;
        }

        gameManager.RestoreDestroyedSlot(row, col);
        Debug.Log($"Slot ({row}, {col}) reconstruído!");
        return true;
    }
}
