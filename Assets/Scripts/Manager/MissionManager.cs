using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionManager : MonoBehaviour
{
    public static MissionManager MMInstance {  get; private set; }
    public int enemyKill;
    [SerializeField] private Transform content;
    private List<Transform> missionList;

    private void Awake()
    {
        MMInstance = this;
    }

    private void Start()
    {
        missionList = new List<Transform>();
        foreach (Transform t in content)
        {
            missionList.Add(t);
        }
    }

    public void AddEnemyKill()
    {
        enemyKill++;

        if (enemyKill <= 5)
        {
            missionList[0].GetChild(1).GetComponent<TextMeshProUGUI>().text = "Kill 5 Zombies (" + enemyKill + "/5)";
            if (enemyKill == 5)
            {
                missionList[0].GetChild(2).GetComponent<Button>().onClick.AddListener(() =>
                {
                    GameManager.GMInstance.AddMoney(100);
                    missionList[0].GetChild(2).GetChild(0).gameObject.SetActive(false); 
                    missionList[0].GetChild(2).GetChild(1).gameObject.SetActive(true);
                    missionList[0].GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
                });
                missionList[0].GetChild(2).GetChild(0).GetComponent<Image>().color = Color.yellow;
            }
        }
    }
}
