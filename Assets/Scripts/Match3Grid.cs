using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Match3Grid : MonoBehaviour
{
    [Header("Grid Settings")]
    public int width = 8;
    public int height = 8;
    public float cellSize = 2f;
    public Vector3 gridOrigin = Vector3.zero;
    
    [Header("Prefabs - 3D Objects")]
    public GameObject[] itemPrefabs; // Different colored/typed 3D items
    
    [Header("Cursor Settings")]
    public GameObject cursorPrefab; // Optional visual cursor
    public Color cursorColor = Color.yellow;
    public float cursorHeight = 2f; // How far in front of items the cursor floats
    public float cursorScale = 1.5f; // Make cursor bigger
    
    [Header("Manager References")]
    public ScoreManager scoreManager;
    public BossHP bossHP;
    
    [Header("Game Settings")]
    public int pointsPerItem = 10;
    public bool useScoreManager = true; // Toggle to use ScoreManager or not
    
    [Header("Character Bonuses")]
    public int pigeontonBonusItemType = 5; // PizzaSlice = 5 (Element 5 in your prefabs)
    public int squeaksBonusItemType = 1; // Cap = 1 (Element 1 in your prefabs)
    public float bonusMultiplier = 2f; // 2x points for bonus items
    public int healthRegenPerBonusItem = 10; // HP restored per bonus item matched
    public int maxHealthRegenPercent = 20; // Maximum 20% of max health can be regenerated
    
    [Header("Trap Items")]
    public int blockerItemType = 6; // Paint Can = 6 (Element 6 - can't be matched)
    public float blockerSpawnChance = 0.15f; // 15% chance to spawn blocker instead of regular item
    
    [Header("Danger Items - Damages Player & Heals Boss")]
    public int dangerItemType = 7; // Set to item type that hurts player when matched (e.g., 7 for trash/poison)
    public float dangerSpawnChance = 0.1f; // 10% chance to spawn danger item
    public int dangerItemDamage = 20; // Damage to player when matched
    public int dangerItemBossHeal = 15; // HP restored to boss when matched
    public bool enableDangerItems = true; // Toggle danger item system on/off
    
    public int player1Score = 0;
    public int player2Score = 0;
    public int currentPlayer = 1; // 1 or 2
    
    public int player1Health = 100; // Player 1 starting health
    public int player2Health = 100; // Player 2 starting health
    
    private int player1MaxHealth = 100; // Player 1 max health for regen cap
    private int player2MaxHealth = 100; // Player 2 max health for regen cap
    
    private GameObject[,] grid;
    private HashSet<Vector2Int> blockerPositions = new HashSet<Vector2Int>(); // Track blocker positions
    private Vector2Int cursorPosition = new Vector2Int(0, 0);
    private GameObject selectedItem = null;
    private Vector2Int selectedPos;
    private bool isProcessing = false;
    private bool itemSelected = false;
    
    private GameObject cursorVisual;
    private Dictionary<GameObject, Material> originalMaterials = new Dictionary<GameObject, Material>();
    
    void Start()
    {
        grid = new GameObject[width, height];
        
        // Store max health values
        player1MaxHealth = player1Health;
        player2MaxHealth = player2Health;
        
        // DIAGNOSTIC CODE: Check all prefab item types
        Debug.Log($"=== CHECKING ALL ITEM PREFAB TYPES ===");
        for (int i = 0; i < itemPrefabs.Length; i++)
        {
            if (itemPrefabs[i] != null)
            {
                Match3Item itemComp = itemPrefabs[i].GetComponent<Match3Item>();
                if (itemComp != null)
                {
                    Debug.Log($"Element {i}: {itemPrefabs[i].name} → itemType = {itemComp.itemType}");
                    
                    // Check for duplicate itemTypes
                    if (itemComp.itemType == blockerItemType && i != blockerItemType)
                    {
                        Debug.LogError($"⚠️ WARNING: Element {i} ({itemPrefabs[i].name}) has itemType={blockerItemType} but Blocker Item Type is set to {blockerItemType}!");
                    }
                }
                else
                {
                    Debug.LogError($"Element {i}: {itemPrefabs[i].name} has NO Match3Item component!");
                }
            }
            else
            {
                Debug.LogWarning($"Element {i}: NULL (no prefab assigned)");
            }
        }
        Debug.Log($"Blocker Item Type setting: {blockerItemType}");
        Debug.Log($"===================================");
        
        InitializeGrid();
        CreateCursor();
        UpdateCursorPosition();
        
        Debug.Log($"=== BONUS SYSTEM INITIALIZED ===");
        Debug.Log($"Pigeonton (Player 1) bonus item: Type {pigeontonBonusItemType} (Pizza)");
        Debug.Log($"Squeaks (Player 2) bonus item: Type {squeaksBonusItemType} (Cap)");
        Debug.Log($"Bonus multiplier: {bonusMultiplier}x");
        Debug.Log($"Health regen per bonus item: {healthRegenPerBonusItem} HP");
        Debug.Log($"Max health regen cap: {maxHealthRegenPercent}% of max health");
        Debug.Log($"Paint Can Blocker: Type {blockerItemType} - Cannot be selected or matched!");
        
        if (enableDangerItems)
        {
            Debug.Log($"⚠️ DANGER ITEM: Type {dangerItemType} - Damages player & heals boss when matched!");
            Debug.Log($"   Damage: {dangerItemDamage} HP | Boss Heal: {dangerItemBossHeal} HP");
        }
        
        Debug.Log($"Player 1 Health: {player1Health} | Player 2 Health: {player2Health}");
    }
    
    void Update()
    {
        if (isProcessing) return;
        
        if (!itemSelected)
        {
            // Movement phase - navigate grid
            HandleCursorMovement();
            
            // Selection phase - press space to select
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SelectItemAtCursor();
            }
        }
        else
        {
            // Direction selection phase - press WASD to choose swap direction
            HandleSwapDirection();
            
            // Cancel selection with Escape only
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CancelSelection();
            }
        }
    }
    
    void CreateCursor()
    {
        if (cursorPrefab != null)
        {
            cursorVisual = Instantiate(cursorPrefab);
        }
        else
        {
            // Create a bright, visible 3D cursor
            cursorVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cursorVisual.name = "Cursor";
            Destroy(cursorVisual.GetComponent<Collider>());
            
            // Set bright yellow color with emission for visibility
            MeshRenderer mr = cursorVisual.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.material = new Material(Shader.Find("Standard"));
                mr.material.color = cursorColor;
                mr.material.EnableKeyword("_EMISSION");
                mr.material.SetColor("_EmissionColor", cursorColor * 2f);
            }
        }
    }
    
    void HandleCursorMovement()
    {
        Vector2Int movement = Vector2Int.zero;
        
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            movement = new Vector2Int(0, 1);
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            movement = new Vector2Int(0, -1);
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            movement = new Vector2Int(-1, 0);
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            movement = new Vector2Int(1, 0);
        
        if (movement != Vector2Int.zero)
        {
            Vector2Int newPos = cursorPosition + movement;
            
            // Clamp to grid bounds
            newPos.x = Mathf.Clamp(newPos.x, 0, width - 1);
            newPos.y = Mathf.Clamp(newPos.y, 0, height - 1);
            
            cursorPosition = newPos;
            UpdateCursorPosition();
        }
    }
    
    void SelectItemAtCursor()
    {
        if (grid[cursorPosition.x, cursorPosition.y] != null)
        {
            GameObject itemAtCursor = grid[cursorPosition.x, cursorPosition.y];
            Match3Item itemComponent = itemAtCursor.GetComponent<Match3Item>();
            
            if (itemComponent == null)
            {
                Debug.LogError($"❌ ERROR: Item at cursor has no Match3Item component!");
                return;
            }
            
            int itemType = itemComponent.itemType;
            
            // Debug logging
            Debug.Log($"Attempting to select item at ({cursorPosition.x}, {cursorPosition.y})");
            Debug.Log($"  Item Type: {itemType}");
            Debug.Log($"  Blocker Type: {blockerItemType}");
            Debug.Log($"  Is Blocker: {itemType == blockerItemType}");
            
            // Check if it's a blocker - can't select it!
            if (itemType == blockerItemType)
            {
                Debug.Log($"❌ Can't select paint can! Paint cans are blockers and cannot be moved.");
                return; // Exit without selecting
            }
            
            selectedItem = itemAtCursor;
            selectedPos = cursorPosition;
            itemSelected = true;
            
            HighlightItem(selectedItem, true);
            
            Debug.Log($"✓ Player {currentPlayer} selected item TYPE {itemType} at ({cursorPosition.x}, {cursorPosition.y}). Press WASD to choose swap direction.");
        }
    }
    
    void CancelSelection()
    {
        if (selectedItem != null)
        {
            HighlightItem(selectedItem, false);
        }
        selectedItem = null;
        itemSelected = false;
        Debug.Log("Selection cancelled. Move cursor with WASD and press Space to select.");
    }
    
    void HandleSwapDirection()
    {
        Vector2Int direction = Vector2Int.zero;
        
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            direction = new Vector2Int(0, 1);
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            direction = new Vector2Int(0, -1);
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            direction = new Vector2Int(-1, 0);
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            direction = new Vector2Int(1, 0);
        
        if (direction != Vector2Int.zero)
        {
            Vector2Int targetPos = selectedPos + direction;
            
            // Check if target is within bounds
            if (targetPos.x >= 0 && targetPos.x < width && targetPos.y >= 0 && targetPos.y < height)
            {
                // Check if target is a blocker
                GameObject targetItem = grid[targetPos.x, targetPos.y];
                if (targetItem != null)
                {
                    Match3Item targetComponent = targetItem.GetComponent<Match3Item>();
                    if (targetComponent != null)
                    {
                        int targetItemType = targetComponent.itemType;
                        if (targetItemType == blockerItemType)
                        {
                            Debug.Log("❌ Can't swap with paint can! Choose a different direction.");
                            return; // Exit without swapping
                        }
                    }
                }
                
                StartCoroutine(TrySwapItems(selectedPos, targetPos));
                itemSelected = false;
            }
            else
            {
                Debug.Log("Can't swap outside grid bounds!");
            }
        }
    }
    
    void UpdateCursorPosition()
    {
        if (cursorVisual != null)
        {
            // Position cursor at the grid item location, slightly in front
            Vector3 worldPos = gridOrigin + new Vector3(-cursorHeight, cursorPosition.y * cellSize, cursorPosition.x * cellSize);
            cursorVisual.transform.position = worldPos;
            
            // Check if cursor is over a blocker and change cursor color
            GameObject itemAtCursor = grid[cursorPosition.x, cursorPosition.y];
            if (itemAtCursor != null)
            {
                Match3Item itemComponent = itemAtCursor.GetComponent<Match3Item>();
                if (itemComponent != null)
                {
                    int itemType = itemComponent.itemType;
                    MeshRenderer mr = cursorVisual.GetComponent<MeshRenderer>();
                    
                    if (itemType == blockerItemType)
                    {
                        // Red cursor over blockers
                        if (mr != null && mr.material != null)
                        {
                            mr.material.color = Color.red;
                            mr.material.SetColor("_EmissionColor", Color.red * 2f);
                        }
                    }
                    else
                    {
                        // Yellow cursor over normal items
                        if (mr != null && mr.material != null)
                        {
                            mr.material.color = cursorColor;
                            mr.material.SetColor("_EmissionColor", cursorColor * 2f);
                        }
                    }
                }
            }
            
            // Make cursor size match cell with slight scale for visibility
            float pulse = 1f + Mathf.Sin(Time.time * 3f) * 0.1f;
            cursorVisual.transform.localScale = new Vector3(0.5f, cellSize * cursorScale * pulse, cellSize * cursorScale * pulse);
            
            cursorVisual.transform.rotation = Quaternion.identity;
        }
    }
    
    void InitializeGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Grid faces camera: Z = horizontal, Y = vertical, X = 0 (flat plane facing camera)
                Vector3 position = gridOrigin + new Vector3(0, y * cellSize, x * cellSize);
                GameObject item = SpawnRandomItem(position);
                grid[x, y] = item;
                
                Match3Item itemComponent = item.GetComponent<Match3Item>();
                if (itemComponent != null)
                {
                    itemComponent.gridPosition = new Vector2Int(x, y);
                    itemComponent.gridManager = this;
                }
                
                // Store original material
                MeshRenderer mr = item.GetComponent<MeshRenderer>();
                if (mr != null && mr.material != null)
                {
                    originalMaterials[item] = mr.material;
                }
            }
        }
        
        // Ensure no initial matches
        while (CheckForMatches().Count > 0)
        {
            ClearAndRefillGrid();
        }
    }
    
    GameObject SpawnRandomItem(Vector3 position)
    {
        int randomIndex = Random.Range(0, itemPrefabs.Length);
        
        // Make sure we don't accidentally pick the blocker or danger item in normal random selection
        if (randomIndex == blockerItemType || (enableDangerItems && randomIndex == dangerItemType))
        {
            // If we randomly selected blocker/danger index, pick a different one
            randomIndex = (randomIndex + 1) % itemPrefabs.Length;
            if (randomIndex == blockerItemType || (enableDangerItems && randomIndex == dangerItemType)) 
                randomIndex = 0; // Safety fallback
        }
        
        // Check if we should spawn a danger item (only if enabled)
        if (enableDangerItems && Random.value < dangerSpawnChance && dangerItemType < itemPrefabs.Length)
        {
            randomIndex = dangerItemType;
            Debug.Log($"☠️ Spawning DANGER ITEM at position {position}");
        }
        // Otherwise check if we should spawn a blocker
        else if (Random.value < blockerSpawnChance && blockerItemType < itemPrefabs.Length)
        {
            randomIndex = blockerItemType;
            Debug.Log($"🎨 Spawning PAINT CAN (blocker) at position {position}");
        }
        
        GameObject item = Instantiate(itemPrefabs[randomIndex], position, Quaternion.identity);
        item.transform.SetParent(transform);
        
        // Debug: Log what was spawned
        Match3Item itemComponent = item.GetComponent<Match3Item>();
        if (itemComponent != null)
        {
            Debug.Log($"Spawned item: {item.name} with Type: {itemComponent.itemType} at {position}");
        }
        else
        {
            Debug.LogError($"Item spawned at {position} has NO Match3Item component!");
        }
        
        return item;
    }
    
    IEnumerator TrySwapItems(Vector2Int pos1, Vector2Int pos2)
    {
        isProcessing = true;
        
        try
        {
            // Swap in grid
            GameObject item1 = grid[pos1.x, pos1.y];
            GameObject item2 = grid[pos2.x, pos2.y];
            
            grid[pos1.x, pos1.y] = item2;
            grid[pos2.x, pos2.y] = item1;
            
            // Update grid positions
            item1.GetComponent<Match3Item>().gridPosition = pos2;
            item2.GetComponent<Match3Item>().gridPosition = pos1;
            
            // Animate swap
            yield return StartCoroutine(AnimateSwap(item1, item2, pos1, pos2));
            
            // Check for matches
            List<Vector2Int> matches = CheckForMatches();
            
            if (matches.Count >= 3)
            {
                // Check if matches contain danger items
                bool hasDangerItems = false;
                int dangerItemCount = 0;
                
                if (enableDangerItems)
                {
                    foreach (Vector2Int pos in matches)
                    {
                        if (grid[pos.x, pos.y] != null)
                        {
                            int itemType = grid[pos.x, pos.y].GetComponent<Match3Item>().itemType;
                            if (itemType == dangerItemType)
                            {
                                hasDangerItems = true;
                                dangerItemCount++;
                            }
                        }
                    }
                }
                
                // If danger items were matched, damage player and heal boss
                if (hasDangerItems)
                {
                    int totalDamage = dangerItemCount * dangerItemDamage;
                    int totalBossHeal = dangerItemCount * dangerItemBossHeal;
                    
                    Debug.Log($"☠️ DANGER! Player {currentPlayer} matched {dangerItemCount} danger item(s)!");
                    Debug.Log($"   Player takes {totalDamage} damage!");
                    Debug.Log($"   Boss heals {totalBossHeal} HP!");
                    
                    // Damage current player
                    if (currentPlayer == 1)
                    {
                        player1Health -= totalDamage;
                        Debug.Log($"   Player 1 Health: {player1Health}");
                        
                        // Check if player died
                        if (player1Health <= 0)
                        {
                            player1Health = 0;
                            Debug.LogError($"💀 PLAYER 1 DEFEATED! Game Over!");
                        }
                    }
                    else
                    {
                        player2Health -= totalDamage;
                        Debug.Log($"   Player 2 Health: {player2Health}");
                        
                        // Check if player died
                        if (player2Health <= 0)
                        {
                            player2Health = 0;
                            Debug.LogError($"💀 PLAYER 2 DEFEATED! Game Over!");
                        }
                    }
                    
                    // Heal boss
                    if (bossHP != null)
                    {
                        bossHP.HealBoss(totalBossHeal);
                        Debug.Log($"   Boss HP restored by {totalBossHeal}!");
                    }
                }
                
                // Calculate points with character bonuses and handle health regeneration
                int totalPoints = CalculatePointsAndHealthRegen(matches);
                
                // Add score to current player
                if (currentPlayer == 1)
                    player1Score += totalPoints;
                else
                    player2Score += totalPoints;
                
                // Update ScoreManager if available
                if (useScoreManager && scoreManager != null)
                {
                    scoreManager.SetCurrentPlayer(currentPlayer);
                    scoreManager.AddScore(totalPoints);
                }
                
                yield return StartCoroutine(ClearMatches(matches));
                yield return StartCoroutine(FillEmptySpaces());
                
                // Check for cascading matches
                while (CheckForMatches().Count >= 3)
                {
                    matches = CheckForMatches();
                    
                    // Check for danger items in cascading matches too
                    if (enableDangerItems)
                    {
                        int cascadeDangerCount = 0;
                        foreach (Vector2Int pos in matches)
                        {
                            if (grid[pos.x, pos.y] != null)
                            {
                                int itemType = grid[pos.x, pos.y].GetComponent<Match3Item>().itemType;
                                if (itemType == dangerItemType)
                                {
                                    cascadeDangerCount++;
                                }
                            }
                        }
                        
                        if (cascadeDangerCount > 0)
                        {
                            int cascadeDamage = cascadeDangerCount * dangerItemDamage;
                            int cascadeBossHeal = cascadeDangerCount * dangerItemBossHeal;
                            
                            Debug.Log($"☠️ CASCADE DANGER! {cascadeDangerCount} more danger item(s) matched!");
                            
                            if (currentPlayer == 1)
                            {
                                player1Health -= cascadeDamage;
                                if (player1Health <= 0) player1Health = 0;
                            }
                            else
                            {
                                player2Health -= cascadeDamage;
                                if (player2Health <= 0) player2Health = 0;
                            }
                            
                            if (bossHP != null)
                            {
                                bossHP.HealBoss(cascadeBossHeal);
                            }
                        }
                    }
                    
                    totalPoints = CalculatePointsAndHealthRegen(matches);
                    
                    if (currentPlayer == 1)
                        player1Score += totalPoints;
                    else
                        player2Score += totalPoints;
                    
                    if (useScoreManager && scoreManager != null)
                    {
                        scoreManager.AddScore(totalPoints);
                    }
                    
                    yield return StartCoroutine(ClearMatches(matches));
                    yield return StartCoroutine(FillEmptySpaces());
                }
                
                // Switch players after all matches
                currentPlayer = (currentPlayer == 1) ? 2 : 1;
                
                if (useScoreManager && scoreManager != null)
                {
                    scoreManager.SetCurrentPlayer(currentPlayer);
                }
                
                Debug.Log($"========== Player {currentPlayer}'s turn ==========");
            }
            else
            {
                // Invalid move - swap back
                Debug.Log("No match! Swapping back...");
                
                grid[pos1.x, pos1.y] = item1;
                grid[pos2.x, pos2.y] = item2;
                
                item1.GetComponent<Match3Item>().gridPosition = pos1;
                item2.GetComponent<Match3Item>().gridPosition = pos2;
                
                yield return StartCoroutine(AnimateSwap(item1, item2, pos2, pos1));
            }
        }
        finally
        {
            // ALWAYS runs, even if there's an error
            if (selectedItem != null)
            {
                HighlightItem(selectedItem, false);
            }
            selectedItem = null;
            isProcessing = false;
        }
    }
    
    int CalculatePointsAndHealthRegen(List<Vector2Int> matches)
    {
        // Determine which item type gets bonus for current player
        int bonusItemType = (currentPlayer == 1) ? pigeontonBonusItemType : squeaksBonusItemType;
        string playerName = (currentPlayer == 1) ? "Pigeonton" : "Squeaks";
        string itemName = (currentPlayer == 1) ? "Pizza" : "Bottle Cap";
        
        // Count regular and bonus items
        int regularItemCount = 0;
        int bonusItemCount = 0;
        
        Debug.Log($"--- Checking {matches.Count} matched items for Player {currentPlayer} ({playerName}) ---");
        
        foreach (Vector2Int pos in matches)
        {
            if (grid[pos.x, pos.y] != null)
            {
                Match3Item itemComponent = grid[pos.x, pos.y].GetComponent<Match3Item>();
                if (itemComponent != null)
                {
                    int itemType = itemComponent.itemType;
                    Debug.Log($"  Position ({pos.x},{pos.y}): Item Type {itemType}");
                    
                    if (itemType == bonusItemType)
                    {
                        bonusItemCount++;
                        Debug.Log($"    ^ BONUS ITEM! ({itemName})");
                    }
                    else
                    {
                        regularItemCount++;
                    }
                }
            }
        }
        
        // Calculate points
        int regularPoints = regularItemCount * pointsPerItem;
        int bonusPoints = Mathf.RoundToInt(bonusItemCount * pointsPerItem * bonusMultiplier);
        int totalPoints = regularPoints + bonusPoints;
        
        // Log results
        Debug.Log($"=== SCORING BREAKDOWN ===");
        Debug.Log($"Regular items: {regularItemCount} x {pointsPerItem} = {regularPoints} points");
        Debug.Log($"Bonus {itemName}s: {bonusItemCount} x {pointsPerItem} x {bonusMultiplier} = {bonusPoints} points");
        
        if (bonusItemCount > 0)
        {
            Debug.Log($"🎉 BONUS! Player {currentPlayer} matched {bonusItemCount} {itemName}(s) for +{bonusPoints - (bonusItemCount * pointsPerItem)} EXTRA points!");
        }
        
        // HEALTH REGENERATION - Always check if bonus items were matched (even if count is 0 from line clears)
        // Calculate actual healing based on bonus items found
        if (bonusItemCount > 0)
        {
            int potentialHealthRegen = bonusItemCount * healthRegenPerBonusItem;
            int actualHealthRegen = 0;
            
            if (currentPlayer == 1)
            {
                // Calculate max regen allowed (20% of max health)
                int maxRegenCap = Mathf.RoundToInt(player1MaxHealth * (maxHealthRegenPercent / 100f));
                int healthMissing = player1MaxHealth - player1Health;
                
                // Can only regen if player has taken damage
                if (healthMissing > 0)
                {
                    // Apply regen, capped at 20% of max health
                    actualHealthRegen = Mathf.Min(potentialHealthRegen, healthMissing, maxRegenCap);
                    player1Health += actualHealthRegen;
                    
                    Debug.Log($"💚 HEALTH REGEN! Player 1 restored {actualHealthRegen} HP (matched {bonusItemCount} {itemName}(s))");
                    Debug.Log($"   Player 1 Health: {player1Health}/{player1MaxHealth}");
                }
                else
                {
                    Debug.Log($"💚 Player 1 already at max health ({player1Health}/{player1MaxHealth}) - no regen needed");
                }
            }
            else
            {
                // Calculate max regen allowed (20% of max health)
                int maxRegenCap = Mathf.RoundToInt(player2MaxHealth * (maxHealthRegenPercent / 100f));
                int healthMissing = player2MaxHealth - player2Health;
                
                // Can only regen if player has taken damage
                if (healthMissing > 0)
                {
                    // Apply regen, capped at 20% of max health
                    actualHealthRegen = Mathf.Min(potentialHealthRegen, healthMissing, maxRegenCap);
                    player2Health += actualHealthRegen;
                    
                    Debug.Log($"💚 HEALTH REGEN! Player 2 restored {actualHealthRegen} HP (matched {bonusItemCount} {itemName}(s))");
                    Debug.Log($"   Player 2 Health: {player2Health}/{player2MaxHealth}");
                }
                else
                {
                    Debug.Log($"💚 Player 2 already at max health ({player2Health}/{player2MaxHealth}) - no regen needed");
                }
            }
        }
        
        Debug.Log($"TOTAL: {totalPoints} points | P1: {player1Score + (currentPlayer == 1 ? totalPoints : 0)}, P2: {player2Score + (currentPlayer == 2 ? totalPoints : 0)}");
        
        return totalPoints;
    }
    
    IEnumerator AnimateSwap(GameObject item1, GameObject item2, Vector2Int pos1, Vector2Int pos2)
    {
        // Grid facing camera positions
        Vector3 target1 = gridOrigin + new Vector3(0, pos2.y * cellSize, pos2.x * cellSize);
        Vector3 target2 = gridOrigin + new Vector3(0, pos1.y * cellSize, pos1.x * cellSize);
        
        float duration = 0.3f;
        float elapsed = 0f;
        
        Vector3 start1 = item1.transform.position;
        Vector3 start2 = item2.transform.position;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            item1.transform.position = Vector3.Lerp(start1, target1, t);
            item2.transform.position = Vector3.Lerp(start2, target2, t);
            
            yield return null;
        }
        
        item1.transform.position = target1;
        item2.transform.position = target2;
    }
    
    List<Vector2Int> CheckForMatches()
    {
        HashSet<Vector2Int> matchedPositions = new HashSet<Vector2Int>();
        HashSet<Vector2Int> match4LineClears = new HashSet<Vector2Int>(); // Track match-4s for line clearing
        
        // Check horizontal matches (along X axis)
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width - 2; x++)
            {
                if (grid[x, y] != null && grid[x + 1, y] != null && grid[x + 2, y] != null)
                {
                    Match3Item item1 = grid[x, y].GetComponent<Match3Item>();
                    Match3Item item2 = grid[x + 1, y].GetComponent<Match3Item>();
                    Match3Item item3 = grid[x + 2, y].GetComponent<Match3Item>();
                    
                    if (item1 != null && item2 != null && item3 != null)
                    {
                        int type1 = item1.itemType;
                        int type2 = item2.itemType;
                        int type3 = item3.itemType;
                        
                        // Check if they match
                        if (type1 == type2 && type2 == type3)
                        {
                            // Skip if blocker type
                            if (type1 == blockerItemType)
                            {
                                Debug.Log($"Found 3 matching paint cans (Type {type1}) at Y={y}, X={x}-{x+2}. BLOCKED - Cannot match!");
                                continue;
                            }
                            
                            // Check if this is a match-4 or more
                            int matchLength = 3;
                            int startX = x;
                            
                            // Check how far the match extends
                            while (startX > 0 && grid[startX - 1, y] != null)
                            {
                                Match3Item prevItem = grid[startX - 1, y].GetComponent<Match3Item>();
                                if (prevItem != null && prevItem.itemType == type1)
                                {
                                    startX--;
                                    matchLength++;
                                }
                                else break;
                            }
                            
                            int endX = x + 2;
                            while (endX < width - 1 && grid[endX + 1, y] != null)
                            {
                                Match3Item nextItem = grid[endX + 1, y].GetComponent<Match3Item>();
                                if (nextItem != null && nextItem.itemType == type1)
                                {
                                    endX++;
                                    matchLength++;
                                }
                                else break;
                            }
                            
                            // If match-4 or more, clear entire ROW
                            if (matchLength >= 4)
                            {
                                Debug.Log($"🚀 MATCH-{matchLength}! Clearing ENTIRE ROW {y}!");
                                for (int clearX = 0; clearX < width; clearX++)
                                {
                                    match4LineClears.Add(new Vector2Int(clearX, y));
                                }
                            }
                            else
                            {
                                // Regular match-3, just add the matched items
                                for (int addX = startX; addX <= endX; addX++)
                                {
                                    matchedPositions.Add(new Vector2Int(addX, y));
                                }
                            }
                        }
                    }
                }
            }
        }
        
        // Check vertical matches (along Y axis)
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height - 2; y++)
            {
                if (grid[x, y] != null && grid[x, y + 1] != null && grid[x, y + 2] != null)
                {
                    Match3Item item1 = grid[x, y].GetComponent<Match3Item>();
                    Match3Item item2 = grid[x, y + 1].GetComponent<Match3Item>();
                    Match3Item item3 = grid[x, y + 2].GetComponent<Match3Item>();
                    
                    if (item1 != null && item2 != null && item3 != null)
                    {
                        int type1 = item1.itemType;
                        int type2 = item2.itemType;
                        int type3 = item3.itemType;
                        
                        // Check if they match
                        if (type1 == type2 && type2 == type3)
                        {
                            // Skip if blocker type
                            if (type1 == blockerItemType)
                            {
                                Debug.Log($"Found 3 matching paint cans (Type {type1}) at X={x}, Y={y}-{y+2}. BLOCKED - Cannot match!");
                                continue;
                            }
                            
                            // Check if this is a match-4 or more
                            int matchLength = 3;
                            int startY = y;
                            
                            // Check how far the match extends
                            while (startY > 0 && grid[x, startY - 1] != null)
                            {
                                Match3Item prevItem = grid[x, startY - 1].GetComponent<Match3Item>();
                                if (prevItem != null && prevItem.itemType == type1)
                                {
                                    startY--;
                                    matchLength++;
                                }
                                else break;
                            }
                            
                            int endY = y + 2;
                            while (endY < height - 1 && grid[x, endY + 1] != null)
                            {
                                Match3Item nextItem = grid[x, endY + 1].GetComponent<Match3Item>();
                                if (nextItem != null && nextItem.itemType == type1)
                                {
                                    endY++;
                                    matchLength++;
                                }
                                else break;
                            }
                            
                            // If match-4 or more, clear entire COLUMN
                            if (matchLength >= 4)
                            {
                                Debug.Log($"🚀 MATCH-{matchLength}! Clearing ENTIRE COLUMN {x}!");
                                for (int clearY = 0; clearY < height; clearY++)
                                {
                                    match4LineClears.Add(new Vector2Int(x, clearY));
                                }
                            }
                            else
                            {
                                // Regular match-3, just add the matched items
                                for (int addY = startY; addY <= endY; addY++)
                                {
                                    matchedPositions.Add(new Vector2Int(x, addY));
                                }
                            }
                        }
                    }
                }
            }
        }
        
        // Merge line clears with regular matches
        foreach (Vector2Int pos in match4LineClears)
        {
            matchedPositions.Add(pos);
        }
        
        return new List<Vector2Int>(matchedPositions);
    }
    
    IEnumerator ClearMatches(List<Vector2Int> matches)
    {
        // First, check for blockers AND danger items adjacent to matches
        HashSet<Vector2Int> blockersToRemove = new HashSet<Vector2Int>();
        HashSet<Vector2Int> dangerItemsToRemove = new HashSet<Vector2Int>();
        
        foreach (Vector2Int matchPos in matches)
        {
            // Check all 4 adjacent positions
            Vector2Int[] adjacentPositions = new Vector2Int[]
            {
                new Vector2Int(matchPos.x + 1, matchPos.y), // Right
                new Vector2Int(matchPos.x - 1, matchPos.y), // Left
                new Vector2Int(matchPos.x, matchPos.y + 1), // Up
                new Vector2Int(matchPos.x, matchPos.y - 1)  // Down
            };
            
            foreach (Vector2Int adjPos in adjacentPositions)
            {
                // Check if position is valid
                if (adjPos.x >= 0 && adjPos.x < width && adjPos.y >= 0 && adjPos.y < height)
                {
                    if (grid[adjPos.x, adjPos.y] != null)
                    {
                        Match3Item adjItem = grid[adjPos.x, adjPos.y].GetComponent<Match3Item>();
                        if (adjItem != null)
                        {
                            // Check if it's a blocker
                            if (adjItem.itemType == blockerItemType)
                            {
                                blockersToRemove.Add(adjPos);
                            }
                            // Check if it's a danger item
                            else if (enableDangerItems && adjItem.itemType == dangerItemType)
                            {
                                dangerItemsToRemove.Add(adjPos);
                            }
                        }
                    }
                }
            }
        }
        
        // Handle danger items adjacent to matches
        if (dangerItemsToRemove.Count > 0)
        {
            int totalDamage = dangerItemsToRemove.Count * dangerItemDamage;
            int totalBossHeal = dangerItemsToRemove.Count * dangerItemBossHeal;
            
            Debug.Log($"☠️ ADJACENT DANGER! {dangerItemsToRemove.Count} danger item(s) next to match!");
            Debug.Log($"   Player {currentPlayer} takes {totalDamage} damage!");
            Debug.Log($"   Boss heals {totalBossHeal} HP!");
            
            // Damage current player
            if (currentPlayer == 1)
            {
                player1Health -= totalDamage;
                if (player1Health <= 0)
                {
                    player1Health = 0;
                    Debug.LogError($"💀 PLAYER 1 DEFEATED! Game Over!");
                }
                Debug.Log($"   Player 1 Health: {player1Health}");
            }
            else
            {
                player2Health -= totalDamage;
                if (player2Health <= 0)
                {
                    player2Health = 0;
                    Debug.LogError($"💀 PLAYER 2 DEFEATED! Game Over!");
                }
                Debug.Log($"   Player 2 Health: {player2Health}");
            }
            
            // Heal boss
            if (bossHP != null)
            {
                bossHP.HealBoss(totalBossHeal);
                Debug.Log($"   Boss HP restored by {totalBossHeal}!");
            }
            
            // Clear the danger items
            foreach (Vector2Int dangerPos in dangerItemsToRemove)
            {
                if (grid[dangerPos.x, dangerPos.y] != null)
                {
                    originalMaterials.Remove(grid[dangerPos.x, dangerPos.y]);
                    Destroy(grid[dangerPos.x, dangerPos.y]);
                    grid[dangerPos.x, dangerPos.y] = null;
                }
            }
        }
        
        // Clear blockers adjacent to matches
        if (blockersToRemove.Count > 0)
        {
            Debug.Log($"🎨 PAINT CANS CLEARED! Removed {blockersToRemove.Count} blocker(s) adjacent to matches!");
            
            foreach (Vector2Int blockerPos in blockersToRemove)
            {
                if (grid[blockerPos.x, blockerPos.y] != null)
                {
                    originalMaterials.Remove(grid[blockerPos.x, blockerPos.y]);
                    Destroy(grid[blockerPos.x, blockerPos.y]);
                    grid[blockerPos.x, blockerPos.y] = null;
                }
            }
        }
        
        // Clear the matched items
        foreach (Vector2Int pos in matches)
        {
            if (grid[pos.x, pos.y] != null)
            {
                originalMaterials.Remove(grid[pos.x, pos.y]);
                Destroy(grid[pos.x, pos.y]);
                grid[pos.x, pos.y] = null;
            }
        }
        
        yield return new WaitForSeconds(0.3f);
    }
    
    IEnumerator FillEmptySpaces()
    {
        // Drop existing items (fall down in Y direction)
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] == null)
                {
                    // Look for item above
                    for (int yAbove = y + 1; yAbove < height; yAbove++)
                    {
                        if (grid[x, yAbove] != null)
                        {
                            grid[x, y] = grid[x, yAbove];
                            grid[x, yAbove] = null;
                            
                            Match3Item item = grid[x, y].GetComponent<Match3Item>();
                            item.gridPosition = new Vector2Int(x, y);
                            
                            Vector3 targetPos = gridOrigin + new Vector3(0, y * cellSize, x * cellSize);
                            StartCoroutine(AnimateItemDrop(grid[x, y], targetPos));
                            break;
                        }
                    }
                }
            }
        }
        
        yield return new WaitForSeconds(0.3f);
        
        // Spawn new items for empty spaces (spawn from above)
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] == null)
                {
                    Vector3 spawnPos = gridOrigin + new Vector3(0, (height + 5) * cellSize, x * cellSize);
                    Vector3 targetPos = gridOrigin + new Vector3(0, y * cellSize, x * cellSize);
                    
                    GameObject newItem = SpawnRandomItem(spawnPos);
                    grid[x, y] = newItem;
                    
                    Match3Item itemComponent = newItem.GetComponent<Match3Item>();
                    itemComponent.gridPosition = new Vector2Int(x, y);
                    itemComponent.gridManager = this;
                    
                    // Store original material
                    MeshRenderer mr = newItem.GetComponent<MeshRenderer>();
                    if (mr != null && mr.material != null)
                    {
                        originalMaterials[newItem] = mr.material;
                    }
                    
                    StartCoroutine(AnimateItemDrop(newItem, targetPos));
                }
            }
        }
        
        yield return new WaitForSeconds(0.3f);
    }
    
    IEnumerator AnimateItemDrop(GameObject item, Vector3 targetPos)
    {
        float duration = 0.3f;
        float elapsed = 0f;
        Vector3 startPos = item.transform.position;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            item.transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }
        
        item.transform.position = targetPos;
    }
    
    void ClearAndRefillGrid()
    {
        originalMaterials.Clear();
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] != null)
                {
                    Destroy(grid[x, y]);
                }
                
                Vector3 position = gridOrigin + new Vector3(0, y * cellSize, x * cellSize);
                GameObject item = SpawnRandomItem(position);
                grid[x, y] = item;
                
                Match3Item itemComponent = item.GetComponent<Match3Item>();
                itemComponent.gridPosition = new Vector2Int(x, y);
                itemComponent.gridManager = this;
                
                // Store original material
                MeshRenderer mr = item.GetComponent<MeshRenderer>();
                if (mr != null && mr.material != null)
                {
                    originalMaterials[item] = mr.material;
                }
            }
        }
    }
    
    void HighlightItem(GameObject item, bool highlight)
    {
        // Check if item still exists
        if (item == null) return;
        
        MeshRenderer mr = item.GetComponent<MeshRenderer>();
        if (mr != null)
        {
            if (highlight)
            {
                // Create new material instance for highlighting
                Material highlightMat = new Material(mr.material);
                highlightMat.color = Color.green;
                mr.material = highlightMat;
            }
            else
            {
                // Restore original material
                if (originalMaterials.ContainsKey(item))
                {
                    mr.material = originalMaterials[item];
                }
            }
        }
    }
}