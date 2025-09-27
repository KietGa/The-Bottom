using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager GMInstance { get; private set; }
    public bool isStart;
    public int drillSpeed = 1;
    public float drillToNextFloors = 100;
    public int totalFloor;
    public int money;
    public int allyLevel;
    public int allyCount;

    [SerializeField] private Transform groundTrans;
    [SerializeField] private Floor floorPrefab;
    [SerializeField] private Floor newFloorPrefab;
    public Ally[] allyPrefabs;
    public Vector3[] allyPos;

    [SerializeField] private TextMeshProUGUI floorText;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private GameObject allyUpgradePage;

    private TextMeshPro currentDrillProgressText;

    private float currentDrillProgress;
    private float timeCounter;

    private void Awake()
    {
        GMInstance = this;
    }

    private void Update()
    {
        if (isStart)
        {
            timeCounter += Time.deltaTime;

            if (timeCounter >= 0.1f)
            {
                currentDrillProgress += (float)drillSpeed / 10;
                float percent = currentDrillProgress * 100 / drillToNextFloors;
                currentDrillProgressText.text = String.Format("{0:0.00}", percent) + "%";
                timeCounter = 0;

                if (currentDrillProgress >= drillToNextFloors)
                {
                    totalFloor++;
                    currentDrillProgress = 0;
                    Destroy(LastFloor().gameObject);
                    SpawnFloor();
                    SpawnNewFloor();
                    SetCurrentTextFloor();
                    UpdateFloorText();
                }
            }

            if (Input.GetMouseButtonDown(0))
            {
                Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero); // Ray from mouse position, no direction needed for a point check

                // Check if the ray hit a collider and if it's this collider
                if (hit.collider != null)
                {
                    if (hit.collider.GetComponent<AllyUpgrade>())
                    {
                        allyUpgradePage.SetActive(true);
                    }
                }
            }
        }
    }

    public void UpgradeAlly()
    {
        allyLevel++;

        for (int i = 0; i < groundTrans.childCount - 1; i++)
        {
            groundTrans.GetChild(i).GetComponent<Floor>().SpawnTroopType();
        }
    }

    public void AddAlly()
    {
        allyCount++;

        for (int i = 0; i < groundTrans.childCount - 1; i++)
        {
            groundTrans.GetChild(i).GetComponent<Floor>().SpawnTroopNumber();
        }
    }


    public void SpawnFloors()
    {
        print(totalFloor);
        for (int i = 0; i < totalFloor - 2; i++)
        {
            SpawnFloorStart();
        }

        SpawnNewFloor();
        SetCurrentTextFloor();
    }

    public void UpdateFloorText()
    {
        floorText.text = "F" + GameManager.GMInstance.totalFloor;
        Leaderboard.LInstance.SetLeaderboard(MenuManager.MMInstance.playerName, totalFloor);
    }

    public void UpdateMoneyText()
    {
        moneyText.text = money + "$";
    }

    public void AddMoney(int add)
    {
        money += add;
        UpdateMoneyText();
    }

    public void SetCurrentTextFloor()
    {
        currentDrillProgressText = GetDrillProgressText();
    }

    private TextMeshPro GetDrillProgressText()
    {
        return LastFloor().GetChild(1).GetChild(1).GetComponent<TextMeshPro>();
    }

    public Transform LastFloor()
    {
        return groundTrans.GetChild(groundTrans.childCount - 1);
    }

    public int LastFloorIndex()
    {
        return groundTrans.childCount - 1;
    }

    public void SpawnNewFloor()
    {
        Vector3 pos = LastFloor().position - new Vector3(0, 3.5f, 0);
        Floor floor = Instantiate(newFloorPrefab, pos, Quaternion.identity, groundTrans);
        floor.SetFloorText(LastFloorIndex());
    }

    public void SpawnFloor()
    {
        Floor floor = Instantiate(floorPrefab, LastFloor().position, Quaternion.identity, groundTrans);
        floor.SpawnTroopNumber();
        floor.SpawnTroopType();
        floor.SetFloorText(LastFloorIndex());
    }

    public void SpawnFloorStart()
    {
        Vector3 pos = LastFloor().position - new Vector3(0, 3.5f, 0);
        Floor floor = Instantiate(floorPrefab, pos, Quaternion.identity, groundTrans);
        floor.SetFloorText(LastFloorIndex());
    }
}
