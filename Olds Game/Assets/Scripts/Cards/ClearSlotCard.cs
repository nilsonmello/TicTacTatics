using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Clear Slot")]
public class ClearSlotCard : Card
{
    private void OnEnable()
    {
        requiresTarget = true;
    }

    public override bool Activate(GameManager gameManager, Player currentPlayer, int targetRow, int targetCol)
    {
        if (gameManager.TryClearSlot(targetRow, targetCol))
        {
            Debug.Log($"Jogador {currentPlayer} limpou o slot ({targetRow}, {targetCol})");
            return true;
        }
        else
        {
            Debug.Log($"[Limpar Slot] Jogada invalida, Slot ({targetRow}, {targetCol}) está vazio ou protegido.");
            return false;
        }
    }
}