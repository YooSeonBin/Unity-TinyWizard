using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;

public class LevelUpManager : MonoBehaviour
{
    public static LevelUpManager Instance;

    public List<UpgradeData> allUpgrades = new List<UpgradeData>();
    public LevelUpUI levelUpUI; 
    public TextMeshProUGUI TopTitle;
    public GameObject BuffEffect;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // 스킬들을 등록해준다.
        allUpgrades = new List<UpgradeData>()
        {
            new UpgradeData(UpgradeId.Damage,       "Damage",            "Attack",  0, 5),
            new UpgradeData(UpgradeId.AttackSpeed,  "Attack Speed",      "Attack",  0, 5),
            new UpgradeData(UpgradeId.AttackRadius, "Scope",             "Attack",  0, 5),

            new UpgradeData(UpgradeId.MoveSpeed,    "Speed",             "Ability", 0, 5),
            new UpgradeData(UpgradeId.JumpForce,    "Jump",              "Ability", 0, 5),
            new UpgradeData(UpgradeId.MaxHp,        "MaxHP",             "Ability", 0, 5),

            new UpgradeData(UpgradeId.BasicAttack,       "Basic Attack",            "Skill",   1, 5),
            new UpgradeData(UpgradeId.IceOrb,       "Ice Orb",            "Skill",   0, 5),
            new UpgradeData(UpgradeId.Fireball,     "Fire Ball",              "Skill",   0, 5),
            new UpgradeData(UpgradeId.FireWalk,     "Fire Walk",              "Skill",   0, 5),
        };
        OnPlayerLevelUp(); //입장할때 선택권을 주기 위해 호출
    }

    // ⭐ 플레이어가 레벨업하면 호출
    public void OnPlayerLevelUp()
    {
        GameManager.Instance.isChoice = true; //선택상태 on
        GameManager.Instance.isPlaying = false; //진행상태 false
        SkillManager.Instance.SkillBoxOff(); //대쉬스킬 안보이게
        MenuManager.Instance.MenuButtonOff(); //메뉴버튼 안보이게
          
        List<UpgradeData> candidates = new List<UpgradeData>();
        // 가능(레벨 미달) 옵션만 모음
        for (int i=0; i<allUpgrades.Count; i++)
        {
            if (allUpgrades[i].isUpgrade)
                candidates.Add(allUpgrades[i]);
        }

        if (candidates.Count == 0)
            return;

        // 디버그 

        List<UpgradeData> selected = new List<UpgradeData>();
        //if (GameManager.Instance._totLevel < 10)
        //{
        //    selected.Add(candidates[0]);
        //    selected.Add(candidates[2]);
        //    selected.Add(candidates[9]);
        //    // UI 보여주기
        //    levelUpUI.Show(selected);
        //}
        //else
        //{
            //1~3개 랜덤 추출
        int count = Mathf.Min(3, candidates.Count);

            for (int i = 0; i < count; i++)
            {
                int index = Random.Range(0, candidates.Count);
                selected.Add(candidates[index]);
                candidates.RemoveAt(index); // 중복 제거
            }

            //UI 보여주기
        levelUpUI.Show(selected);
        //}
        Time.timeScale = 0f;
    }

    // ⭐ UI에서 하나를 선택했을 때 실행됨
    public void OnSelectUpgrade(UpgradeData opt)
    {
        opt.Apply();

        GameManager.Instance.isPlaying = true; //게임 재개

        GameManager.Instance.isChoice = false; //선택상태 off
        Time.timeScale = 1f;  // 게임 재개

        GameObject obj = Instantiate(BuffEffect,
                                    GameManager.Instance.playerData._obj.transform.position,
                                    Quaternion.identity, 
                                    GameManager.Instance.playerData._obj.transform);

        BuffManager.Instance.UpgradeSoundPlay();

        Destroy(obj, 1f);

        SkillManager.Instance.SkillBoxOn(); //대쉬스킬 보이게
        MenuManager.Instance.MenuButtonOn(); //메뉴버튼 보이게
    }
}
