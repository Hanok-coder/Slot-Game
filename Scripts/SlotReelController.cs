using System.Collections;
using UnityEngine;

public class SlotReelController : MonoBehaviour
{
    [Header("Assign Row_1, Row_2, Row_3 in order")]
    public Transform[] rows;

    [Header("Manager References")]
    public SlotScoreManager scoreManager;
    public SlotAudioManager audioManager;

    [Header("Spin Settings")]
    public float spinSpeed = 18f;
    public float symbolSpacing = 1.5f;   // Exact Y gap between your child symbols (1, -0.5, -2, -3.5, -5)
    public int uniqueSymbolCount = 4;    // 4 unique symbols (the 5th is the duplicate of the 1st)

    [Header("Timing Settings")]
    public float baseSpinTime = 1.2f;      // How long Row_1 spins before stopping
    public float delayBetweenStops = 0.5f; // Extra time before Row_2 and Row_3 stop

    private float startY;
    private float loopHeight;
    private bool isSpinning = false;
    private int[] stoppedSymbolIndices;

    void Start()
    {
        if (rows != null && rows.Length > 0)
        {
            int firstIndex = 0;
            startY = rows[firstIndex].localPosition.y;
        }

        // 4 unique symbols * 1.5 spacing = 6.0 units before hitting the 5th duplicate
        loopHeight = uniqueSymbolCount * symbolSpacing;
        stoppedSymbolIndices = new int[rows.Length];
    }

    // Call this method from SlotLever when the lever is pulled
    public void StartSpin()
    {
        if (isSpinning) return;

        isSpinning = true;

        for (int i = 0; i < rows.Length; i++)
        {
            // Each row spins longer than the previous one so they stop Row_1 -> Row_2 -> Row_3
            float duration = baseSpinTime + (i * delayBetweenStops);
            StartCoroutine(SpinSingleRow(i, duration));
        }
    }

    private IEnumerator SpinSingleRow(int rowIndex, float spinDuration)
    {
        Transform row = rows[rowIndex];
        float elapsed = 0f;

        // 1. Continuous seamless loop
        while (elapsed < spinDuration)
        {
            elapsed += Time.deltaTime;

            // Move the row UP (increasing Y)
            Vector3 pos = row.localPosition;
            pos.y += spinSpeed * Time.deltaTime;

            // Once we reach the 5th duplicate symbol, wrap seamlessly back to the 1st
            if (pos.y >= startY + loopHeight)
            {
                pos.y -= loopHeight;
            }

            row.localPosition = pos;
            yield return null;
        }

        // 2. Pick a random symbol (0 = 7, 1 = Cherry, 2 = Bell, 3 = BAR)
        int targetSymbolIndex = Random.Range(0, uniqueSymbolCount);
        stoppedSymbolIndices[rowIndex] = targetSymbolIndex;

        // Calculate the exact aligned Y coordinate
        float targetY = startY + (targetSymbolIndex * symbolSpacing);

        // 3. Keep moving forward until crossing the exact target Y (never snaps backwards)
        while (true)
        {
            Vector3 pos = row.localPosition;
            float prevY = pos.y;
            pos.y += spinSpeed * Time.deltaTime;

            // Handle wrap-around if needed while approaching the target
            if (pos.y >= startY + loopHeight)
            {
                pos.y -= loopHeight;
                prevY -= loopHeight;
            }

            // Check if we crossed the target coordinate on this frame
            if (prevY <= targetY && pos.y >= targetY)
            {
                // Snap cleanly to the exact grid position
                pos.y = targetY;
                row.localPosition = pos;
                break;
            }

            row.localPosition = pos;
            yield return null;
        }

        // 4. When Row_3 finishes stopping, unlock the lever and check for a win
        if (rowIndex == rows.Length - 1)
        {
            isSpinning = false;
            CheckResult();
        }
    }

    private void CheckResult()
    {
        int r1 = 0;
        int r2 = 1;
        int r3 = 2;

        Debug.Log($"Stopped on symbols: Row_1 = {stoppedSymbolIndices[r1]}, Row_2 = {stoppedSymbolIndices[r2]}, Row_3 = {stoppedSymbolIndices[r3]}");

        if (stoppedSymbolIndices[r1] == stoppedSymbolIndices[r2] &&
            stoppedSymbolIndices[r2] == stoppedSymbolIndices[r3])
        {
            Debug.Log("JACKPOT! All 3 rows match!");

            if (scoreManager != null)
            {
                scoreManager.AddJackpotScore();
            }

            if (audioManager != null)
            {
                audioManager.PlaySFX(audioManager.jackpot);
            }
        }
    }
}