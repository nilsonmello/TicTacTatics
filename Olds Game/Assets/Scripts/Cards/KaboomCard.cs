using UnityEngine;

[CreateAssetMenu(menuName = "KaboomCard")]
public class KaboomCard : Card
{

    public override bool Activate(GameManager gameManager, Player currentPlayer)
    {
        if (!gameManager.CanPlay()) return false;

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                gameManager.TryClearSlot(row, col);
            }
        }

        gameManager.ClearAllBlockadesAndShields();

        // Escolhe um slot aleatório para destruir
        Vector2Int randomSlot;
        do
        {
            int randRow = Random.Range(0, 3);
            int randCol = Random.Range(0, 3);
            randomSlot = new Vector2Int(randRow, randCol);
        }
        while (gameManager.IsSlotDestroyed(randomSlot.x, randomSlot.y));

        gameManager.DestroySlot(randomSlot.x, randomSlot.y);

        Debug.Log("Kabooooom - destruiu o slot " + randomSlot);

        return true;
    }
}
