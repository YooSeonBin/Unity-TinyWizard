using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class AuthUIController : MonoBehaviour
{
    [Header("API")]
    public AuthApi api;

    [Header("UI")]
    public TMP_InputField idInput;
    public TMP_InputField pwInput;
    public TextMeshProUGUI guideLines; 
    public TextMeshProUGUI resultText;

    public GameObject resultPanel;
    public GameObject playPanel; //게임 시작 버튼

    public Button registerButton;
    public Button loginButton;                                                                                                                                                                                                                                                                                                                                                                              
    //public Button meButton;
    //public Button logoutButton;

    //public Text resultText;

    private void Awake()
    {
        if (api == null) api = FindObjectOfType<AuthApi>();

        //registerButton.onClick.AddListener(OnClickRegister);
        //loginButton.onClick.AddListener(OnClickLogin);
        //meButton.onClick.AddListener(OnClickMe);
        //logoutButton.onClick.AddListener(OnClickLogout);

        //SetResult("Ready.");
    }

    public void OnClickRegister()
    {
        UISoundManager.Instance.BasicClickPlay();

        string id = idInput.text.Trim();
        string pw = pwInput.text;

        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(pw))
        {
            SetResult("Please enter ID/PW");
            return;
        }

        SetButtonsInteractable(false);
        SetGuide("Registering...");

        StartCoroutine(api.Register(id, pw, (res, status, raw) =>
        {
            SetButtonsInteractable(true);

            if (status == 200 && res != null && res.result == "OK")
            {
                SetGuide("Success Register!");
                return;
            }
            else if (status == 409)
            {
                // 409는 UnityWebRequest에서도 실패 취급일 수 있어서 raw/res 둘 다 대비
                string code = (res != null && !string.IsNullOrEmpty(res.result)) ? res.result : raw;
                SetResult("Duplication ID");
            }
            else
            {
                SetResult($"Failed Register! Retry Please.");
            }
        }));
    }

    public void OnClickLogin()
    {
        UISoundManager.Instance.BasicClickPlay();

        string id = idInput.text.Trim();
        string pw = pwInput.text;

        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(pw))
        {
            SetResult("Please enter ID/PW");
            return;
        }

        SetButtonsInteractable(false);
        SetGuide("Logining...");

        StartCoroutine(api.Login(id, pw, (res, status, raw) =>
        {
            SetButtonsInteractable(true);

            if (status == 200 && res != null && res.result == "OK")
            {
                SetGuide("Success Login! (Saved Token)");
                //게임플레이 UI 띄워서 씬 진입

                playPanel.SetActive(true);
                return;
            }
            else if (status == 401)
            {
                SetResult("Failed Login: Check ID/PW");
            }
            else
            {
                SetResult($"Failed Login! Retry Please.");
            }
        }));
    }

    private void OnClickMe()
    {
        SetButtonsInteractable(false);
        SetResult("내 정보 조회 중...");

        StartCoroutine(api.GetMe((me, status, raw) =>
        {
            SetButtonsInteractable(true);

            if (status == 200 && me != null)
            {
                SetResult($"✅ 내 정보\nid={me.id}\nusername={me.username}");
            }
            else if (status == 401)
            {
                SetResult("❌ 토큰 없음/만료됨. 다시 로그인해줘.");
            }
            else
            {
                SetResult($"❌ 조회 실패 (status={status})\n{raw}");
            }
        }));
    }

    private void OnClickLogout()
    {
        api.Logout();
        SetResult("✅ 로그아웃 완료 (토큰 삭제됨)");
    }

    private void SetButtonsInteractable(bool on)
    {
        registerButton.interactable = on;
        loginButton.interactable = on;
        //meButton.interactable = on;
        //logoutButton.interactable = on;
    }

    private void SetGuide(string msg)
    {
        guideLines.text = msg;
    }
    private void SetResult(string msg)
    {
        resultText.text = msg;
        resultPanel.SetActive(true);
    }

    public void CloseResult()
    {
        UISoundManager.Instance.BasicClickPlay();
        resultPanel.SetActive(false);
    }

    public void PlayButtonClick()
    {
        UISoundManager.Instance.GamePlayClickPlay();
        SceneManager.LoadScene("GameScene");
    }
}
