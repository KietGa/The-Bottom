using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.CloudSave;
using Unity.Services.CloudSave.Models;
using UnityEngine;

public class CloudSaveManager : MonoBehaviour
{
    public static CloudSaveManager CSInstance {  get; private set; }

    private void Awake()
    {
        CSInstance = this;
    }

    private async void Update()
    {
        if (Input.GetKeyDown(KeyCode.S)) 
        {
            await SaveData();
        }
    }

    public async Task SaveData()
    {
        var data = new Dictionary<string, object>();
        data.Add("totalFloor", GameManager.GMInstance.totalFloor);
        data.Add("money", GameManager.GMInstance.money);
        await CloudSaveService.Instance.Data.Player.SaveAsync(data);
        print("save");
    }


    public async Task LoadData()
    {
        Dictionary<string, Item> serverData = await CloudSaveService.Instance.Data.Player.LoadAsync(
            new HashSet<string> { "totalFloor", "money" });

        if (serverData.ContainsKey("totalFloor"))
        {
            GameManager.GMInstance.totalFloor = int.Parse(serverData["totalFloor"].Value.GetAsString());
        }
        if (serverData.ContainsKey("money"))
        {
            print(int.Parse(serverData["money"].Value.GetAsString()));
            GameManager.GMInstance.money = int.Parse(serverData["money"].Value.GetAsString());
        }

        GameManager.GMInstance.SpawnFloors();
        GameManager.GMInstance.UpdateMoneyText();
    }

    public async void DeleteKey()
    {
        var deleteOptions = new Unity.Services.CloudSave.Models.Data.Player.DeleteOptions()
        {
            WriteLock = null
        };
        await CloudSaveService.Instance.Data.Player.DeleteAsync("firstData", deleteOptions);
    }

    public async void RetriveAllKeys()
    {
        List<ItemKey> allKeys = await CloudSaveService.Instance.Data.Player.ListAllKeysAsync();

        foreach (ItemKey key in allKeys)
        {
            print(key.Key);
        }
    }
}
