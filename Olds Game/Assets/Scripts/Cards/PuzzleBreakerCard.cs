using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Cards/Puzzle Breaker")]
public class PuzzleBreakerCard : Card
{
    private void OnEnable()
    {
        requiresTarget = false;
    }

    public override bool Activate(GameManager gameManager, Player currentPlayer)
    {
        List<Vector2Int> enemyPieces = new();
        List<Vector2Int> ownPieces = new();

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                string symbol = gameManager.GetBoardSymbol(row, col);
                Vector2Int pos = new(row, col);

                if (symbol == Player.X.ToString() || symbol == Player.O.ToString())
                {
                    if (symbol == currentPlayer.ToString())
                        ownPieces.Add(pos);
                    else
                        enemyPieces.Add(pos);
                }
            }
        }

        bool actionPerformed = false;

        foreach (var pos in ShuffleList(enemyPieces))
        {
            if (gameManager.TryClearSlot(pos.x, pos.y))
            {
                Debug.Log($"[Quebra-Cabeça] destruiu uma peça inimiga em ({pos.x}, {pos.y})");
                actionPerformed = true;
                break;
            }
        }

        foreach (var pos in ShuffleList(ownPieces))
        {
            if (gameManager.TryClearSlot(pos.x, pos.y))
            {
                Debug.Log($"[Quebra-Cabeça] destruiu sua peça em ({pos.x}, {pos.y})");
                actionPerformed = true;
                break;
            }
        }

        return actionPerformed;
    }

    private List<Vector2Int> ShuffleList(List<Vector2Int> input)
    {
        List<Vector2Int> shuffled = new(input);
        for (int i = 0; i < shuffled.Count; i++)
        {
            int randIndex = Random.Range(i, shuffled.Count);
            (shuffled[i], shuffled[randIndex]) = (shuffled[randIndex], shuffled[i]);
        }
        return shuffled;
    }
}
