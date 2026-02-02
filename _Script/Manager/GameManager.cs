using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    #region Singleton
    // * 싱글톤 패턴
    //- 객체의 인스턴스가 오직 1개인 코드 패턴
    //- 인스턴스를 전역적으로 공유한다.

    private static GameManager s_instance = null;

    public static GameManager Instance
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

            playerData = new PlayerData(objPlayer, new PlayerSkill()); //Player의 기본 데이터 세팅
        }
        else
        {
            Destroy(gameObject);
        }

    }

    #endregion

    public GameObject objPlayer;
    public Image fill;
    private float CurrentFillMaxWidth =>
    ((RectTransform)fill.transform.parent).rect.width;
    private float CurrentBackGroundHeight =>
    ((RectTransform)fill.transform.parent).rect.height; 
    private float _maxExp = 0f;

    public Text level;
    public GameObject LevelParent;
    public TMP_Text ScoreText;
    public TMP_Text TimeText;
    private float _time;

    public GameObject ResultPanel;
    public TMP_Text ResultText;
    public TMP_Text rLevelText;
    public TMP_Text rTimeText;
    public TMP_Text rScoreText;


    public int _totLevel => playerData._skillLevel._damageLevel + //플레이어 스킬 토탈 레벨
                            + playerData._skillLevel._attackSpeedLevel
                            + playerData._skillLevel._attackRadiusLevel
                            + playerData._skillLevel._speedLevel
                            + playerData._skillLevel._jumpForceLevel
                            + playerData._skillLevel._maxHpLevel
                            + playerData._skillLevel._basicAttacklLevel
                            + playerData._skillLevel._IceOrbLevel
                            + playerData._skillLevel._fireballLevel
                            + playerData._skillLevel._fireWalkLevel;

    private Effect effect;

    public Effect Effects
    {
        get { return effect; }
    }

    public PlayerData playerData { get; set; }
    public bool isJump = false;
    public bool isChoice = false;
    public bool isPlaying = true;
    public bool isGameClear = false;
    public bool isGameEnd = false;

    private float _score;
    private float _monsterCount;

    private float _mimicCount;
    public float Score
    {
        get { return _score; }
        set
        {
            _score = value;
            ScoreText.text = $"Score : {_score}";
        }
    }
    public float MonsterCount
    {
        get { return _monsterCount; }
        set { _monsterCount = value; }
    }
    public float MimicCount
    {
        get { return _mimicCount; }
        set { _mimicCount = value; }
    }

    void Start()
    {
        BGMManager.Instance.BgmSet();

        _maxExp = Mathf.Ceil(PlayerCriteriaExp * (PlayerLevel * 1.5f) * 0.05f);
        fill.rectTransform.sizeDelta = new Vector2(0f, CurrentBackGroundHeight);
        level.text = $"Lv. {PlayerLevel}";
        effect = new Effect();
    }

    private void Update()
    {
        _time += Time.deltaTime;
        TimeText.text = $"Time : {_time:0.0}";
        float maxWidth = CurrentFillMaxWidth;

        fill.rectTransform.sizeDelta =
            new Vector2(maxWidth * (PlayerExp / _maxExp), CurrentBackGroundHeight); 
    }
    public void AddExp(float _exp) //Expcoin을 먹을 경우 호출되는 함수
    {
        PlayerExp += _exp;

        float maxWidth = CurrentFillMaxWidth;

        if (PlayerExp < _maxExp)
        {
            fill.rectTransform.sizeDelta =
                new Vector2(maxWidth * (PlayerExp / _maxExp), CurrentBackGroundHeight);
        }
        else
        {
            PlayerExp -= _maxExp;
            PlayerLevel++;
            _maxExp = Mathf.Ceil(PlayerCriteriaExp * (PlayerLevel * 1.5f) * 0.05f);
            level.text = $"Lv. {PlayerLevel}";

            maxWidth = CurrentFillMaxWidth;

            if (PlayerExp == 0)
                fill.rectTransform.sizeDelta = new Vector2(0f, CurrentBackGroundHeight);
            else
                fill.rectTransform.sizeDelta =
                    new Vector2(maxWidth * (PlayerExp / _maxExp), CurrentBackGroundHeight);
             

            LevelUpManager.Instance.OnPlayerLevelUp(); // 레벨업시 스킬업 카드 셀렉 UI 호출
        }
    }

    public void AddHp(float _hp)
    {
        PlayerHp += _hp;
        if(PlayerHp > PlayerMaxHp)
            PlayerHp = PlayerMaxHp;

        PlayerHitHandler.Instance.SetHealthBar(PlayerHp, PlayerMaxHp);
    }

    public void ShowResultPanel() // 게임종료시 (사망 or 클리어) 결과화면 표시
    {
        if (isGameClear)
        {
            ResultText.text = "VICTORY!";
        }

        if (isGameEnd)
        {
            ResultText.text = "FAILED..";
            ResultText.color = Color.red;
        }

        rLevelText.text = $"Level : {_totLevel-1}";
        rTimeText.text = $"Time : {_time:0.0}";
        rScoreText.text = $"Score : {Score}";

        ResultPanel.SetActive(true);
    }
    public void RePlay() // 결과화면 버튼 이벤트
    {
        SceneManager.LoadScene("GameScene"); 
    }
    public void Home() // 결과화면 버튼 이벤트
    {
        SceneManager.LoadScene("MainScene");
        BGMManager.Instance.MainBgmPlay();
    }

    #region Player   
    public float PlayerHp
    {
        get { return playerData._hp; }
        set { playerData.PlayerHpSet = value; }

    }
    public float PlayerHpMinus
    {
        set { playerData.PlayerHpMinusSet = value; }

    }
    public float PlayerMaxHp
    {
        get { return playerData._maxHp; }
        set { playerData.PlayerMaxHpSet = value; }
    }
    public float PlayerGold
    {
        get { return playerData._gold; }
        set { playerData.PlayerGoldSet = value; }
    }
    public float PlayerLevel
    {
        get { return playerData._level; }
        set { playerData.PlayerLevelSet = value; }
    }
    public float PlayerExp
    {
        get { return playerData._exp; }
        set { playerData.PlayerExpSet = value; }
    }
    public float PlayerCriteriaExp
    {
        get { return playerData._criteriaExp; }
        set { playerData.PlayerCriteriaExpSet = value; }
    }
    public float PlayerSpeed
    {
        get { return playerData._speed; }
        set { playerData.PlayerSpeedSet = value; }
    }
    public float PlayerJumpForce
    {
        get { return playerData._jumpForce; }
        set { playerData.PlayerJumpForceSet = value; }
    }
    public float PlayerAttackForce
    {
        get { return playerData._attackForce; }
        set { playerData.PlayerAttackForceSet = value; }
    }
    public float PlayerAttackSpeed
    {
        get { return playerData._attackSpeed; }
        set { playerData.PlayerAttackSpeedSet = value; }
    }
    public float PlayerAttackFlyingSpeed
    {
        get { return playerData._attackFlyingSpeed; }
        set { playerData.PlayerAttackFlyingSpeedSet = value; }
    }
    public float PlayerAttackRadius
    {
        get { return playerData._attackRadius; }
        set { playerData.PlayerAttackRadiusSet = value; }
    }
    //레벨업
    public int PlayerStatDamage
    {
        get { return playerData._skillLevel._damageLevel; }
        set { playerData._skillLevel._damageLevel = value; }
    } 

    public int PlayerStatAttackSpeed
    { 
        get { return playerData._skillLevel._attackSpeedLevel; }
        set { playerData._skillLevel._attackSpeedLevel = value; }
    }

    public int PlayerStatAttackRadius
    { 
        get { return playerData._skillLevel._attackRadiusLevel; }
        set { playerData._skillLevel._attackRadiusLevel = value; }
    }

    public int PlayerStatSpeed
    { 
        get { return playerData._skillLevel._speedLevel; }
        set { playerData._skillLevel._speedLevel = value; }
    }

    public int PlayerStatJumpForce
    { 
        get { return playerData._skillLevel._jumpForceLevel; }
        set { playerData._skillLevel._jumpForceLevel = value; }
    }

    public int PlayerStatMaxHp
    { 
        get { return playerData._skillLevel._maxHpLevel; }
        set { playerData._skillLevel._maxHpLevel = value; }
    }
    public int PlayerSkillBasicAttack
    {
        get { return playerData._skillLevel._basicAttacklLevel; }
        set { playerData._skillLevel._basicAttacklLevel = value; }
    }
    public int PlayerSkillIceOrb
    { 
        get { return playerData._skillLevel._IceOrbLevel; }
        set { playerData._skillLevel._IceOrbLevel = value; }
    }
    public int PlayerSkillFireBall
    {
        get { return playerData._skillLevel._fireballLevel; }
        set { playerData._skillLevel._fireballLevel = value; }
    }
    public int PlayerSkillFireWalk
    {
        get { return playerData._skillLevel._fireWalkLevel; }
        set { playerData._skillLevel._fireWalkLevel = value; }
    }

    public PlayerStatus PlayerStatus
    {
        set { playerData.PlayerStatusSet = value; }
    }
    #endregion
}
