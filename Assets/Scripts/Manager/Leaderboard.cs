using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dan.Main;
using Unity.Services.Core;
using TMPro;

public class Leaderboard : MonoBehaviour
{
    public static Leaderboard LInstance {  get; private set; }

    [SerializeField] private Transform titleBoard;
    [SerializeField] private Transform boardContent;

    private string publicKey = "c20f5f55223dd286a817630f5c131c5b1c5701b0bef79b7cce649ab4d26468a5";

    private void Awake()
    {
        LInstance = this;
    }

    public void GetLeaderboard()
    {
        LeaderboardCreator.GetLeaderboard(publicKey, (msg) =>
        {
            foreach (Transform board in boardContent)
            {
                if (board != titleBoard)
                {
                    DestroyImmediate(board.gameObject);
                }
            }

            foreach (var item in msg)
            {
                Transform newBoard = Instantiate(Resources.Load<Transform>("Board"), boardContent);

                newBoard.GetChild(0).GetComponent<TextMeshProUGUI>().text = item.Username;
                newBoard.GetChild(1).GetComponent<TextMeshProUGUI>().text = item.Score.ToString();
            }
        });
    }

    public void SetLeaderboard(string username, int score)
    {
        LeaderboardCreator.UploadNewEntry(publicKey, username, score, (msg) =>
        {
            GetLeaderboard();
        });
    }
}
