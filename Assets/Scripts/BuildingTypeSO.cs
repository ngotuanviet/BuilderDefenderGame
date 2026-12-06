using UnityEngine;
[CreateAssetMenu(menuName = "ScriptableObject/BuildingType")]
public class BuildingTypeSO : ScriptableObject
{
    public string nameString;
    public Transform prefab;
    public ResourceGeneratorData resourceGeneratorData;
    public Sprite sprite;
    public bool hasResourceGeneratorData;
    public float minConstructionRadius;
    public ResourceAmount[] constructionResourceCostArray;
    public int maxHealthAmount;
    public float constructionTimerMax;
    public string GetConstructionResourceCostString()
    {
        string str = "";
        foreach (ResourceAmount resourceAmount in constructionResourceCostArray)
        {
            str += "<color=#" + resourceAmount.resourceType.colorHex + ">" + resourceAmount.resourceType.nameShort + resourceAmount.amount + "</color> ";
        }
        return str;
    }

}
