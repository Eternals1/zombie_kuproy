using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int level = 1;
    public int maxLevel = 30;

    public int currentExp = 0;
    public int expToNext = 10;

    public System.Action<int> OnLevelUp;   // event level up

    void Start()
    {
        // update UI pertama kali
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateExpUI(currentExp, expToNext, level);
        }
    }

    public void AddExp(int amount)
    {
        if (level >= maxLevel) return;

        currentExp += amount;
        Debug.Log($"[PlayerStats] Tambah EXP {amount}, total sekarang = {currentExp}/{expToNext}");

        bool leveledUp = false;

        while (currentExp >= expToNext && level < maxLevel)
        {
            currentExp -= expToNext;
            level++;

            // skala kebutuhan EXP
            expToNext = Mathf.RoundToInt(expToNext * 1.2f);

            leveledUp = true;
            Debug.Log($"[PlayerStats] LEVEL UP! Level = {level}");

            OnLevelUp?.Invoke(level);
        }

        // update tulisan exp di UI
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateExpUI(currentExp, expToNext, level);
        }
        else
        {
            Debug.LogWarning("[PlayerStats] GameManager.Instance NULL, UI EXP tidak bisa diupdate.");
        }
    }
}
