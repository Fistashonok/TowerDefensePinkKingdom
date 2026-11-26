using UnityEngine;
using TMPro;
using System.Collections;

public class ResourceManager : MonoBehaviour
{
    public int wheat = 0;
    public int bread = 0;

    public int wheatPerBatch = 50;
    public int breadPerBatch = 5;
    public float processingTime = 30f;

    public TMP_Text wheatText;
    public TMP_Text breadText;

    private bool isProcessing = false;

    private void Start()
    {
        UpdateUI();
    }

    public void AddWheat(int amount)
    {
        wheat += amount;
        UpdateUI();

        if (!isProcessing && wheat >= wheatPerBatch)
        {
            StartCoroutine(ProcessWheat());
        }
    }

    private IEnumerator ProcessWheat()
    {
        isProcessing = true;

        while (wheat >= wheatPerBatch)
        {
            Debug.Log("Mill started processing wheat!");

            yield return new WaitForSeconds(processingTime);

            wheat -= wheatPerBatch;
            bread += breadPerBatch;

            UpdateUI();

            Debug.Log("Mill produced 5 bread!");
        }

        isProcessing = false;
    }

    public bool SpendBread(int amount)
    {
        if (bread < amount)
            return false;

        bread -= amount;
        UpdateUI();
        return true;
    }

    private void UpdateUI()
    {
        if (wheatText != null)
            wheatText.text = "Wheat: " + wheat;

        if (breadText != null)
            breadText.text = "Bread: " + bread;
    }

    [ContextMenu("Test: Add 50 Wheat")]
    private void TestAddWheat()
    {
        AddWheat(50);
    }
}