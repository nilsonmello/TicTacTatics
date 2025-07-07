using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public enum Player { X, O }

public class GameManager : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite xSprite;
    public Sprite oSprite;
    public Sprite blockedSlotSprite;
    public Sprite clearedSlotSprite;
    public Sprite destroyedSlotSprite;

    [Header("Cartas dos Jogadores")]
    public List<Card> cardDeck;
    public GameObject cardPrefab;
    public Transform cardSpawnParent;
    public Button passTurnButton;
    private const int BLOCK_DURATION = 3;
    private const float cardOffsetX = 3f;

    private Player currentPlayer = Player.X;
    private string[,] board = new string[3, 3];
    private bool gameOver = false;

    [Header("Dicionários e uso de cartas")]
    private Dictionary<Vector2Int, int> blockedSlots = new();
    private Dictionary<Vector2Int, Slot> slotDictionary = new();
    private Dictionary<Vector2Int, int> shieldedPieces = new();
    private HashSet<Vector2Int> destroyedSlots = new();
    private List<CardObject> currentTurnCards = new();
    private bool hasUsedCardThisTurn = false;
    private bool hasPlayedPieceThisTurn = false;
    public CardObject pendingCardTarget = null;
    public CardObject canActiveCard = null;
    private bool hasRefreshedCardsThisTurn = false;
    public Button restartButton;

    [Header("Indicador visual de Turno")]
    public TextMeshProUGUI turnText;
    public Image turnPanelImage;
    public Color colorX = Color.cyan;
    public Color colorO = Color.red;
    public Button refreshCardsButton;

    [Header("Energia")]
    public int energyX = 10;
    public int energyO = 10;
    public int energyRegen = 1;

    public TextMeshProUGUI energyText;

    [Header("Linha de vitória")]
    public GameObject victoryLinePrefab;
    private GameObject currentVictoryLine;
    public TurnTimer turnTimer;

    private void Start()
    {
        UpdateTurnIndicator();

        if (restartButton != null)
            restartButton.interactable = false;

        Slot[] slots = FindObjectsByType<Slot>(FindObjectsSortMode.None);

        foreach (Slot slot in slots)
        {
            string[] nameParts = slot.gameObject.name.Split('_');

            if (nameParts.Length == 3 && nameParts[0] == "Slot")
            {
                int row = int.Parse(nameParts[1]);
                int col = int.Parse(nameParts[2]);

                slot.Init(this, row, col);
                board[row, col] = "";

                slotDictionary[new Vector2Int(row, col)] = slot;
            }
            else
            {
                Debug.LogWarning("Slot incorreto, o certo é: Slot_row_col");
            }
        }

        GenerateNewTurnCards();
        UpdatePassTurnButton();

        if (turnTimer != null)
        {
            turnTimer.StartTimer(OnTimeOver);
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (pendingCardTarget != null || canActiveCard != null)
            {
                if (!IsClickOnUI() && !IsClickOnCard())
                {
                    if (pendingCardTarget != null)
                    {
                        pendingCardTarget.DeselectVisual();
                        pendingCardTarget = null;
                    }

                    if (canActiveCard != null)
                    {
                        canActiveCard.DeselectVisual();
                        canActiveCard = null;
                    }
                }
            }
        }
    }

    public void OccupySlot(int row, int col, Slot slot)
    {
        if (gameOver) return;

        if (IsSlotDestroyed(row, col))
        {
            Debug.Log("Este slot está destruído e não pode ser usado.");
            pendingCardTarget?.Shake();
            return;
        }

        Vector2Int pos = new(row, col);

        if (pendingCardTarget != null)
        {
            bool validPlay = pendingCardTarget.cardData.Activate(this, currentPlayer, row, col);

            if (validPlay)
            {
                ResolveCardUsage(pendingCardTarget);
                return;
            }
            else
            {
                Debug.Log("Jogada invalida. Carta foi desselecionada.");
                pendingCardTarget?.Shake();
                pendingCardTarget.DeselectVisual();
                pendingCardTarget = null;
                return;
            }
        }

        if (IsSlotBlocked(row, col) || hasPlayedPieceThisTurn || hasUsedCardThisTurn)
        {
            Debug.Log("Você já fez uma ação neste turno ou o slot está bloqueado.");
            pendingCardTarget?.Shake();
            return;
        }

        string symbol = currentPlayer == Player.X ? "X" : "O";
        board[row, col] = symbol;
        slot.SetSymbol(currentPlayer == Player.X ? xSprite : oSprite);
        slot.isOccupied = true;

        hasPlayedPieceThisTurn = true;

        turnTimer?.StopTimer();

        var victoryPositions = CheckVictory(row, col, symbol);
        if (victoryPositions != null)
        {
            gameOver = true;
            turnTimer?.StopTimer();
            Debug.Log($"{symbol} venceu!");

            if (restartButton != null)
                restartButton.interactable = true;

            ShowVictoryLine(victoryPositions);
        }

        UpdatePassTurnButton();
    }

    public void OnRestartButtonPressed()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnPassTurnPressed()
    {
        if (!gameOver && (hasPlayedPieceThisTurn || hasUsedCardThisTurn))
        {
            SwitchTurn();
        }
        else
        {
            Debug.Log("Você precisa jogar uma peça ou uma carta antes de passar o turno.");
        }
    }

    private void SwitchTurn()
    {
        currentPlayer = currentPlayer == Player.X ? Player.O : Player.X;

        hasUsedCardThisTurn = false;
        hasPlayedPieceThisTurn = false;
        pendingCardTarget = null;
        hasRefreshedCardsThisTurn = false;

        UpdateTurnIndicator();

        List<Vector2Int> toUnblock = new();
        Dictionary<Vector2Int, int> updatedBlockedSlots = new();

        foreach (var kvp in blockedSlots)
        {
            int remaining = kvp.Value - 1;
            if (remaining <= 0)
                toUnblock.Add(kvp.Key);
            else
                updatedBlockedSlots[kvp.Key] = remaining;
        }

        blockedSlots = updatedBlockedSlots;

        foreach (var pos in toUnblock)
        {
            if (slotDictionary.TryGetValue(pos, out Slot slot))
            {
                board[pos.x, pos.y] = "";
                slot.SetSymbol(clearedSlotSprite);
                slot.isOccupied = false;
            }
        }

        List<Vector2Int> toRemoveShield = new();
        Dictionary<Vector2Int, int> updatedShieldedPieces = new();

        foreach (var kvp in shieldedPieces)
        {
            int remaining = kvp.Value - 1;
            if (remaining <= 0)
                toRemoveShield.Add(kvp.Key);
            else
                updatedShieldedPieces[kvp.Key] = remaining;
        }

        foreach (var pos in toRemoveShield)
        {
            shieldedPieces.Remove(pos);
            if (slotDictionary.TryGetValue(pos, out Slot slot))
            {
                slot.ShowShieldIcon(false);
            }
        }

        shieldedPieces = updatedShieldedPieces;

        GenerateNewTurnCards();
        UpdatePassTurnButton();
        RegenEnergy(energyRegen);

        if (turnTimer != null)
        {
            turnTimer.StartTimer(OnTimeOver);
        }
    }

    private void UpdatePassTurnButton()
    {
        if (passTurnButton != null)
            passTurnButton.interactable = (hasPlayedPieceThisTurn || hasUsedCardThisTurn) && !gameOver;

        if (refreshCardsButton != null)
            refreshCardsButton.interactable = !hasRefreshedCardsThisTurn && !gameOver;
    }

    private void GenerateNewTurnCards()
    {
        foreach (var card in currentTurnCards)
            card.DestroyWithEffect();

        currentTurnCards.Clear();

        Vector3 basePos = cardSpawnParent.position - new Vector3(cardOffsetX, 0, 0);

        for (int i = 0; i < 3; i++)
        {
            int index = Random.Range(0, cardDeck.Count);
            Card data = cardDeck[index];

            Vector3 spawnPos = basePos + new Vector3(i * cardOffsetX, 0, 0);
            GameObject obj = Instantiate(cardPrefab, spawnPos, Quaternion.identity, cardSpawnParent);

            CardObject cardObj = obj.GetComponent<CardObject>();
            cardObj.cardData = data;
            cardObj.Init(this);

            cardObj.PlaySpawnEffect();

            currentTurnCards.Add(cardObj);

        }
    }

    public bool CanPlay() => !gameOver;
    public Player GetCurrentPlayer() => currentPlayer;
    public bool HasPendingCard() => pendingCardTarget != null;
    public void OnSlotClickedWhilePendingCard(int row, int col, Slot slot)
    {
        if (pendingCardTarget == null) return;

        bool validPlay = pendingCardTarget.cardData.Activate(this, currentPlayer, row, col);

        if (validPlay)
        {
            ResolveCardUsage(pendingCardTarget);

        }
        else
        {
            Debug.Log("Jogada invalida. Carta foi desselecionada.");
            pendingCardTarget.Shake();
            pendingCardTarget.DeselectVisual();
            pendingCardTarget = null;
        }
        return;
    }

    public bool TryClearSlot(int row, int col)
    {
        if (IsSlotDestroyed(row, col)) return false;

        Vector2Int pos = new Vector2Int(row, col);

        if (!slotDictionary.TryGetValue(pos, out Slot slot)) return false;

        string symbol = board[row, col];

        if (string.IsNullOrEmpty(symbol)) return false;
        if (symbol != "X" && symbol != "O") return false;
        if (IsShielded(row, col)) return false;

        board[row, col] = "";
        slot.SetSymbol(clearedSlotSprite);
        slot.isOccupied = false;

        return true;
    }

    public void UseCard(CardObject card)
    {
        if (hasUsedCardThisTurn || hasPlayedPieceThisTurn)
        {
            Debug.Log("Você já fez uma ação neste turno.");
            card.Shake();
            return;
        }

        if (currentPlayer == Player.X && energyX < card.cost)
        {
            Debug.Log("Você não tem energia para usar essa carta");
            card.Shake();

            return;
        }

        if (currentPlayer == Player.O && energyO < card.cost)
        {
            Debug.Log("Você não tem energia para usar essa carta");
            card.Shake();

            return;
        }

        if (card.cardData.requiresTarget)
        {
            if (canActiveCard != null)
            {
                canActiveCard.DeselectVisual();
                canActiveCard = null;
            }

            if (pendingCardTarget != null)
            {
                pendingCardTarget.DeselectVisual();
            }

            pendingCardTarget = card;
            card.SelectVisual();
            Debug.Log("Clique em um slot para aplicar o efeito.");
            return;
        }

        if (canActiveCard == card)
        {
            bool validplay = card.cardData.Activate(this, currentPlayer);

            if (validplay)
            {
                ResolveCardUsage(card);
            }
            else
            {
                card.Shake();
                Debug.Log("Inválido");
            }
        }
        else
        {
            if (pendingCardTarget != null)
            {
                pendingCardTarget.DeselectVisual();
                pendingCardTarget = null;
            }

            if (canActiveCard != null)
            {
                canActiveCard.DeselectVisual();
            }

            canActiveCard = card;
            card.SelectVisual();
            Debug.Log("Clique novamente pra usar");
        }
    }

    public void BlockSlot(int row, int col)
    {
        Vector2Int pos = new(row, col);

        if (slotDictionary.TryGetValue(pos, out Slot slot))
        {
            if (slot.isOccupied) return;

            blockedSlots[pos] = BLOCK_DURATION;
            board[row, col] = "";
            slot.SetSymbol(blockedSlotSprite);
            slot.isOccupied = true;
        }
    }

    public bool IsSlotBlocked(int row, int col)
    {
        return blockedSlots.ContainsKey(new Vector2Int(row, col));
    }

    private List<Vector2Int> CheckVictory(int row, int col, string symbol)
    {
        List<Vector2Int> positions = new();

        if (board[row, 0] == symbol && board[row, 1] == symbol && board[row, 2] == symbol)
        {
            positions.Add(new(row, 0));
            positions.Add(new(row, 1));
            positions.Add(new(row, 2));
            return positions;
        }

        if (board[0, col] == symbol && board[1, col] == symbol && board[2, col] == symbol)
        {
            positions.Add(new(0, col));
            positions.Add(new(1, col));
            positions.Add(new(2, col));
            return positions;
        }

        if (row == col && board[0, 0] == symbol && board[1, 1] == symbol && board[2, 2] == symbol)
        {
            positions.Add(new(0, 0));
            positions.Add(new(1, 1));
            positions.Add(new(2, 2));
            return positions;
        }

        if (row + col == 2 && board[0, 2] == symbol && board[1, 1] == symbol && board[2, 0] == symbol)
        {
            positions.Add(new(0, 2));
            positions.Add(new(1, 1));
            positions.Add(new(2, 0));
            return positions;
        }

        return null;
    }

    private void UpdateTurnIndicator()
    {
        if (turnText != null)
            turnText.text = $"Player's Turn: {currentPlayer}";

        if (turnPanelImage != null)
            turnPanelImage.color = currentPlayer == Player.X ? colorX : colorO;

        if (energyText != null)
        {
            int energy = currentPlayer == Player.X ? energyX : energyO;
            energyText.text = $"Energy: {energy}";
        }
    }

    public string GetBoardSymbol(int row, int col) => board[row, col];

    public void ApplyShield(int row, int col, int duration)
    {
        Vector2Int pos = new(row, col);
        shieldedPieces[pos] = duration;

        if (slotDictionary.TryGetValue(pos, out Slot slot))
        {
            slot.ShowShieldIcon(true);
        }
    }

    public bool IsShielded(int row, int col)
    {
        return shieldedPieces.ContainsKey(new Vector2Int(row, col));
    }

    public void OnRefreshCardsPressed()
    {
        if (hasRefreshedCardsThisTurn || gameOver) return;

        GenerateNewTurnCards();
        hasRefreshedCardsThisTurn = true;
        UpdatePassTurnButton();
    }

    public void ResolveCardUsage(CardObject card)
    {
        RemoveEnergy(card);
        UpdateTurnIndicator();

        currentTurnCards.Remove(card);
        card.DestroyWithEffect();
        pendingCardTarget = null;
        canActiveCard = null;
        hasUsedCardThisTurn = true;
        UpdatePassTurnButton();

        turnTimer?.StopTimer();
    }

    public void ClearAllBlockadesAndShields()
    {
        blockedSlots.Clear();
        shieldedPieces.Clear();

        foreach (var kvp in slotDictionary)
        {
            Slot slot = kvp.Value;
            Vector2Int pos = kvp.Key;

            board[pos.x, pos.y] = "";
            slot.SetSymbol(clearedSlotSprite);
            slot.isOccupied = false;
            slot.ShowShieldIcon(false);
        }
    }

    public void RemoveEnergy(CardObject card)
    {
        if (currentPlayer == Player.X && energyX >= card.cost)
        {
            energyX -= card.cost;
        }

        if (currentPlayer == Player.O && energyO >= card.cost)
        {
            energyO -= card.cost;
        }
    }

    public void RegenEnergy(int energyregeneration)
    {
        if (currentPlayer == Player.X)
            energyX = Mathf.Min(energyX + energyregeneration, 10);

        if (currentPlayer == Player.O)
            energyO = Mathf.Min(energyO + energyregeneration, 10);

        UpdateTurnIndicator();
    }

    private bool IsClickOnUI()
    {
        return UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
    }

    private bool IsClickOnCard()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider != null)
        {
            return hit.collider.GetComponent<CardObject>() != null;
        }

        return false;
    }

    public void DestroySlot(int row, int col)
    {
        Vector2Int pos = new(row, col);
        if (slotDictionary.TryGetValue(pos, out Slot slot))
        {
            destroyedSlots.Add(pos);
            board[row, col] = "";
            slot.SetSymbol(destroyedSlotSprite);
            slot.isOccupied = true;
        }
    }

    public bool IsSlotDestroyed(int row, int col)
    {
        return destroyedSlots.Contains(new Vector2Int(row, col));
    }

    public void RestoreDestroyedSlot(int row, int col)
    {
        Vector2Int pos = new(row, col);

        if (!destroyedSlots.Contains(pos)) return;

        destroyedSlots.Remove(pos);

        if (slotDictionary.TryGetValue(pos, out Slot slot))
        {
            board[row, col] = "";
            slot.SetSymbol(clearedSlotSprite);
            slot.isOccupied = false;
        }
    }

    private void ShowVictoryLine(List<Vector2Int> positions)
    {
        if (positions.Count != 3 || victoryLinePrefab == null) return;

        Vector3 start = slotDictionary[positions[0]].transform.position;
        Vector3 end = slotDictionary[positions[2]].transform.position;

        Vector3 center = (start + end) / 2f;
        Vector3 direction = (end - start).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        currentVictoryLine = Instantiate(victoryLinePrefab, center, Quaternion.Euler(0, 0, angle));

        SpriteRenderer sr = currentVictoryLine.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingLayerName = "New Layer 2";
        }
    }

    private void OnTimeOver()
    {
        Debug.Log("Acabou o tempoooo");
        SwitchTurn();
    }
}