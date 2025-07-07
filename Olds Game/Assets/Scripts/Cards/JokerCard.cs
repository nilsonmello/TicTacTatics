using UnityEngine;

[CreateAssetMenu(menuName = "Cards/JokerCard")]
public class JokerCard : Card
{
    [HideInInspector]
    public Card transformedCard;  // Carta sorteada que vai substituir a coringa na jogada

    public JokerCard()
    {
        requiresTarget = false; // inicialmente não precisa de alvo
    }

    // Método chamado para ativar, já com ou sem alvo (dependendo da carta sorteada)
    public override bool Activate(GameManager gameManager, Player currentPlayer)
    {
        if (!gameManager.CanPlay()) return false;

        if (transformedCard == null)
        {
            Debug.LogError("JokerCard não foi transformada em nenhuma carta.");
            return false;
        }

        if (transformedCard.requiresTarget)
        {
            Debug.Log("A carta transformada requer alvo, aguarde seleção.");
            // Aqui só diz que vai aguardar o fluxo normal do GameManager para escolher alvo
            return false;
        }
        else
        {
            // Ativa direto o efeito da carta sorteada
            bool result = transformedCard.Activate(gameManager, currentPlayer);
            transformedCard = null; // Reseta para próximo uso
            return result;
        }
    }
}
