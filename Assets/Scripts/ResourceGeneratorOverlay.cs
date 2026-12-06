using UnityEngine;
using TMPro;

public class ResourceGeneratorOverlay : MonoBehaviour
{
    [SerializeField] private ResourceGeneration resourceGeneration;
    private Transform barTransform;
    private void Start()
    {
        resourceGeneration.GetResourceGeneratorData();
        ResourceGeneratorData resourceGeneratorData = resourceGeneration.GetResourceGeneratorData();
        barTransform = transform.Find("bar");
        transform.Find("icon").GetComponent<SpriteRenderer>().sprite = resourceGeneratorData.resourceType.sprite;
        transform.Find("text").GetComponent<TextMeshPro>().SetText(resourceGeneration.GetAmountGeneratePerSecond().ToString("F1"));
    }
    private void Update()
    {
        barTransform.localScale = new Vector3(1 - resourceGeneration.GetTimerNormalized(), 1, 1);
    }
}
