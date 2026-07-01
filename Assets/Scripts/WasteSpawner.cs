using UnityEngine;

public class WasteSpawner : MonoBehaviour
{
    private WasteItem[] allWastes;

    void Start()
    {
        allWastes = FindObjectsByType<WasteItem>(FindObjectsSortMode.None);
    }

    public void SpawnRandom()
    {
        int inactiveCount = 0;
        foreach (var w in allWastes)
            if (!w.gameObject.activeSelf) inactiveCount++;

        if (inactiveCount == 0) return;

        int pick = Random.Range(0, inactiveCount);
        int idx = 0;
        foreach (var w in allWastes)
        {
            if (!w.gameObject.activeSelf)
            {
                if (idx == pick) { w.gameObject.SetActive(true); w.ResetPosition(); return; }
                idx++;
            }
        }
    }
}
