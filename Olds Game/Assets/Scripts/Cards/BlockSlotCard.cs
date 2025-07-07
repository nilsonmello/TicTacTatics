using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Block Slot")]
public class BlockSlotCard : Card
{
    private void OnEnable()
    {
        requiresTarget = true;
    }

    public override bool Activate(GameManager gameManager, Player player, int row = -1, int col = -1)
    {
        if (row < 0 || col < 0)
        {
            Debug.Log("Posição inválida");
            return false;
        }

        if (gameManager.IsSlotBlocked(row, col) || gameManager.GetBoardSymbol(row, col) != "")
        {
            Debug.Log("Não pode bloquear um slot ocupado ou já bloqueado");
            return false;
        }

        gameManager.BlockSlot(row, col);
        Debug.Log($"{player} bloqueou o slot ({row},{col})");
        return true;
    }
}
