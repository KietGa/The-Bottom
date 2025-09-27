using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static GameManager;

public class Floor : MonoBehaviour
{
    public void SetFloorText(int num)
    {
        transform.GetChild(0).GetChild(2).GetChild(0).GetComponent<TextMeshPro>().text = "F" + num; 
    }

    public void SpawnTroopType()
    {
        Transform allies = transform.GetChild(2).transform;
        int count = allies.childCount;

        for (int j = 0; j < count; j++)
        {
            Ally ally = Instantiate(GMInstance.allyPrefabs[GMInstance.allyLevel], allies.GetChild(j).position, allies.GetChild(j).rotation, allies);
            ally.SetSpriteOrder(-j);
            Destroy(allies.GetChild(j).gameObject);
        }
    }

    public void SpawnTroopNumber()
    {
        Transform allies = transform.GetChild(2).transform;
        Ally ally = Instantiate(GMInstance.allyPrefabs[GMInstance.allyLevel], allies);
        ally.SetSpriteOrder(-GMInstance.allyCount);
        ally.transform.localPosition = GMInstance.allyPos[GMInstance.allyCount];
    }
}
