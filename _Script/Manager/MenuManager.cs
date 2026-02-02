using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MenuManager : MonoBehaviour
{
    #region Singleton
    // * 싱글톤 패턴
    //- 객체의 인스턴스가 오직 1개인 코드 패턴
    //- 인스턴스를 전역적으로 공유한다.

    private static MenuManager s_instance = null;

    public static MenuManager Instance
    {
        get
        {
            if (s_instance == null)
                return null;
            return s_instance;
        }
    }

    private void Awake()
    {
        if (s_instance == null)
        {
            s_instance = this;
            DontDestroyOnLoad(gameObject); //이렇게하면 씬을 전환해도 object가 삭제되지 않는다. 
        }
        else
        {
            Destroy(gameObject);
        }

    }
    #endregion

    public GameObject MenuButton;
    public GameObject MenuList;
    public GameObject InfoPanel;
    public GameObject OptionPanel;

    public TMP_Text _maxHP;
    public TMP_Text _speed;
    public TMP_Text _jump;
    public TMP_Text _damage;
    public TMP_Text _attackSpeed;
    public TMP_Text _scope;

    public TMP_Text _basicAttack;
    public TMP_Text _iceOrb;
    public TMP_Text _fireBall;
    public TMP_Text _fireWalk;

    private bool isShowInfoPanel = false;
    private bool isShowOptionPanel = false;

    private void Update() 
    {
        if (GameManager.Instance.isChoice || GameManager.Instance.isGameClear || GameManager.Instance.isGameEnd)
            return;

        if (Input.GetKeyDown(KeyCode.Escape)) //UI 닫을때 상황 체크
        {
            if (isShowInfoPanel || isShowOptionPanel)
            {
                ClosePanel(); 
            }
            else
            {
                if (GameManager.Instance.isPlaying)
                {
                    //BGMManager.Instance.BgmStop();
                    MenuList.SetActive(true);
                    MenuButtonOff();
                    GameManager.Instance.isPlaying = false;
                    Time.timeScale = 0f;
                }
                else
                {
                    //BGMManager.Instance.BgmStart();
                    MenuList.SetActive(false);
                    MenuButtonOn();
                    GameManager.Instance.isPlaying = true;
                    Time.timeScale = 1f;
                }
            }
        }
    }

    public void PlayingGame() //플레이 버튼 이벤트
    {
        UISoundManager.Instance.BasicClickPlay();

        MenuList.SetActive(false);
        MenuButton.SetActive(true);
        GameManager.Instance.isPlaying = true;
        Time.timeScale = 1f;
    }

    public void OpenInfoPanel() //정보 패널 노출
    {
        UISoundManager.Instance.BasicClickPlay();

        if(isShowOptionPanel)
        {
            isShowOptionPanel = false;
            ClosePanel();
        } 

        //킬때 현재값을 text에 넣어 표기
        _maxHP.text = GameManager.Instance.playerData._maxHp.ToString();
        _speed.text = GameManager.Instance.playerData._speed.ToString();
        _jump.text = GameManager.Instance.playerData._jumpForce.ToString();
        _damage.text = GameManager.Instance.playerData._attackForce.ToString();
        _attackSpeed.text = GameManager.Instance.playerData._attackSpeed.ToString();
        _scope.text = GameManager.Instance.playerData._attackRadius.ToString();

        _basicAttack.text = "Lv." + GameManager.Instance.playerData._skillLevel._basicAttacklLevel.ToString();
        _iceOrb.text = "Lv." + GameManager.Instance.playerData._skillLevel._IceOrbLevel.ToString();
        _fireBall.text = "Lv." + GameManager.Instance.playerData._skillLevel._fireballLevel.ToString();
        _fireWalk.text = "Lv." + GameManager.Instance.playerData._skillLevel._fireWalkLevel.ToString();

        isShowInfoPanel = true;
        InfoPanel.SetActive(true);
    }
    public void OpenOptionPanel() //사운드 설정 패널 노출 (값은 오디오 매니저에서 처리)
    {
        UISoundManager.Instance.BasicClickPlay();

        if (isShowInfoPanel)
        {
            isShowInfoPanel = false;
            ClosePanel();
        }

        isShowOptionPanel = true;
        OptionPanel.SetActive(true);
    }


    public void ClosePanel() // 노출된 패널 전부 제거
    {
        isShowInfoPanel = false;
        isShowOptionPanel = false;
        InfoPanel.SetActive(false);
        OptionPanel.SetActive(false);
    }

    public void MenuButtonOn()
    {
        MenuButton.SetActive(true);
    }
    public void MenuButtonOff()
    {
        MenuButton.SetActive(false);
    }
}
