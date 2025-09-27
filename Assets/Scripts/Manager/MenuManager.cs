using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public static MenuManager MMInstance {  get; private set; }

    [Header("Input")]
    [SerializeField] private TMP_InputField regUsername;
    [SerializeField] private TMP_InputField regPassword;
    [SerializeField] private TextMeshProUGUI regAno;
    [SerializeField] private TMP_InputField loginUsername;
    [SerializeField] private TMP_InputField loginPassword;
    [SerializeField] private TextMeshProUGUI loginAno;
    [SerializeField] private TextMeshProUGUI playerNameText;

    [Header("Button")]
    [SerializeField] private Button signUpBtn;
    [SerializeField] private Button loginPageBtn;
    [SerializeField] private Button loginBtn;
    [SerializeField] private Button logoutBtn;
    [SerializeField] private Button signUpPageBtn;
    [SerializeField] private Button menuBtn;

    [Header("Page")]
    [SerializeField] private GameObject signUpPage;
    [SerializeField] private GameObject loginPage;
    public GameObject gamePage;
    [SerializeField] private GameObject menuPage;
    [SerializeField] private GameObject loadingPage;

    public string playerName;

    private void Awake()
    {
        MMInstance = this;
    }

    private void Start()
    {
        menuBtn.onClick.AddListener(() =>
        {
            if (AuthManager.AMInstace.IsInit())
            {
                loadingPage.SetActive(true);

                if (AuthManager.AMInstace.HaveLogIn())
                {
                    AutoLogin();
                }
                else
                {
                    loginPage.SetActive(true);
                    menuPage.SetActive(false);
                }

                loadingPage.SetActive(false);
            }
        });

        loginPageBtn.onClick.AddListener(() =>
        {
            signUpPage.SetActive(false);
            loginPage.SetActive(true);
        });

        signUpPageBtn.onClick.AddListener(() => 
        {
            signUpPage.SetActive(true);
            loginPage.SetActive(false);
        });

        logoutBtn.onClick.AddListener(() =>
        {
            AuthManager.AMInstace.LogOut();
            loginPage.SetActive(true);
            gamePage.SetActive(false);
        });

        signUpBtn.onClick.AddListener(SignUp);
        loginBtn.onClick.AddListener(Login);
    }

    private async void AutoLogin()
    {
        string username = PlayerPrefs.GetString("username");
        string password = PlayerPrefs.GetString("password");
        bool result = await AuthManager.AMInstace.Login(username, password);

        if (result)
        {
            ToGame();
        }
        else
        {
            regAno.text = "Sign Up Failed!";
        }
    }

    private async void SignUp()
    {
        if (AuthManager.AMInstace.IsInit())
        {
            bool result = await AuthManager.AMInstace.SignUp(regUsername.text, regPassword.text);

            if (result)
            {
                ToGame();
            }
            else
            {
                regAno.text = "Sign Up Failed!";
            }
        }
        else
        {
            regAno.text = "Failed to connect to server!";
        }
    }

    private async void Login()
    {
        if (AuthManager.AMInstace.IsInit())
        {
            bool result = await AuthManager.AMInstace.Login(loginUsername.text, loginPassword.text);

            if (result)
            {
                ToGame();
            }
            else
            {
                regAno.text = "Login Failed!";
            }
        }
        else
        {
            regAno.text = "Failed to connect to server!";
        }
    }

    private async void ToGame()
    {
        loadingPage.SetActive(true);
        gamePage.SetActive(true);
        loginPage.SetActive(false);
        signUpPage.SetActive(false);
        menuPage.SetActive(false);
        await CloudSaveManager.CSInstance.LoadData();
        playerName = await AuthManager.AMInstace.GetPlayerName();
        GameManager.GMInstance.UpdateFloorText();
        playerNameText.text = playerName;
        GameManager.GMInstance.isStart = true;
        loadingPage.SetActive(false);
    }
}
