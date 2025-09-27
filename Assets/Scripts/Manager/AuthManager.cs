using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;

public class AuthManager : MonoBehaviour
{
    public static AuthManager AMInstace {  get; private set; }

    private async void Awake()
    {
        AMInstace = this;
        await UnityServices.InitializeAsync();
    }

    public bool HaveLogIn()
    {
        string username = PlayerPrefs.GetString("username");
        string password = PlayerPrefs.GetString("password");
        return !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password);
    }

    public async Task<bool> SignUp(string username, string password)
    {
        try
        {
            PlayerPrefs.SetString("username", username);
            PlayerPrefs.SetString("password", password);
            await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(username, password);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> Login(string username, string password)
    {
        try
        {
            PlayerPrefs.SetString("username", username);
            PlayerPrefs.SetString("password", password);
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void LogOut()
    {
        PlayerPrefs.SetString("username", "");
        PlayerPrefs.SetString("password", "");
        AuthenticationService.Instance.SignOut();
    }

    public async Task<string> GetPlayerName()
    {
        if (string.IsNullOrEmpty(AuthenticationService.Instance.PlayerName))
        {
            await AuthenticationService.Instance.UpdatePlayerNameAsync("Player");
        }

        return AuthenticationService.Instance.PlayerName;
    }

    public string GetPlayerId()
    {
        return AuthenticationService.Instance.PlayerId;
    }

    public bool IsInit()
    {
        return UnityServices.State == ServicesInitializationState.Initialized;
    }
}
