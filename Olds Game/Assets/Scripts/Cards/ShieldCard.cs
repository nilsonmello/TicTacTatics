using UnityEngine;

[CreateAssetMenu(menuName = "Cards/Shield")]
public class ShieldCard : Card
{
    private void OnEnable()
    {
        requiresTarget = true;
    }

    public override bool Activate(GameManager gameManager, Player currentPlayer, int targetRow, int targetCol)
    {
        string symbol = gameManager.GetBoardSymbol(targetRow, targetCol);

        if (string.IsNullOrEmpty(symbol))
        {
            Debug.Log("[Blindagem] Você só pode proteger as suas peças.");
            return false;
        }

        if ((currentPlayer == Player.X && symbol != "X") || (currentPlayer == Player.O && symbol != "O"))
        {
            Debug.Log("[Blindagem] Você só pode proteger as suas peças.");
            return false;
        }

        gameManager.ApplyShield(targetRow, targetCol, 2);
        Debug.Log("[Blindagem] Peça protegida por 2 turnos.");
        return true;
    }
}
