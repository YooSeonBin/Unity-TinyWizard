using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems; 

public class UpgradeCardUI : MonoBehaviour
{
    public Image Display;

    public Sprite DamageImage;
    public Sprite AttackSpeedImage;
    public Sprite AttackRadiusImage;
    public Sprite MoveSpeedImage;
    public Sprite JumpForceImage;
    public Sprite MaxHpImage;
    public Sprite BasicAttackImage;
    public Sprite IceOrbImage;
    public Sprite FireballImage;
    public Sprite FireWalkImage;

    public TextMeshProUGUI TitleText;

    public Image InBackGround;
    public Sprite InBackGroundRed;
    public Sprite InBackGroundGreen;
    public Sprite InBackGroundBlue;

    public Image SubTitle;
    public TextMeshProUGUI SubTitleText;
    public TextMeshProUGUI LevelText;
    public TextMeshProUGUI DescText;

    public Button Button;

    private UpgradeData _option;
    private LevelUpUI _ui;

    private Vector2 _cardOffset = new Vector2(0.9f, 1f);
    private Vector2 _cardAddOffset = new Vector2(0.1f, 0.1f);

    // 옵션 정보 표시
    public void Setup(UpgradeData option, LevelUpUI ui)
    {
        _option = option;
        _ui = ui;
         
        TitleText.text = _option._categoryName;
        SubTitleText.text = _option._displayName;
        LevelText.text = $"Lv. {_option._currentLevel} -> <color=#00FF00>{_option._currentLevel + 1}</color>";

        DescText.text = GetDescription(_option);

        // 인자가 있을 경우 람다식으로 이벤트 부여
        Button.onClick.AddListener(() => _ui.Select(_option)); 
    } 
    public void OnPointerEnter() //마우스 오버 이벤트
    {
        transform.localScale = _cardOffset + _cardAddOffset;
    }
    public void OnPointerExit()
    {
        transform.localScale = _cardOffset;
    }

    // 카드 설명 텍스트
    string GetDescription(UpgradeData opt) //카드 선택에 필요한 내부내용 채우기
    {
        switch (opt._id)
        {
            case UpgradeId.Damage:
                Display.sprite = DamageImage;
                SubTitle.color = Color.red;
                InBackGround.sprite = InBackGroundRed;
                float currentDamage = GameManager.Instance.PlayerAttackForce;
                return $"Damage {currentDamage} => <color=#00FF00>{currentDamage+1}</color>";
            case UpgradeId.AttackSpeed:
                Display.sprite = AttackSpeedImage;
                SubTitle.color = Color.red;
                InBackGround.sprite = InBackGroundRed;
                float currentAttackSpeed = GameManager.Instance.PlayerAttackSpeed; 
                return $"Attack Speed {currentAttackSpeed} => <color=#00FF00>{currentAttackSpeed + 0.5}</color>";
            case UpgradeId.AttackRadius:
                Display.sprite = AttackRadiusImage;
                SubTitle.color = Color.red;
                InBackGround.sprite = InBackGroundRed;
                float currentScope = GameManager.Instance.PlayerAttackRadius;
                return $"Scope {currentScope} => <color=#00FF00>{currentScope + 0.5}</color>"; 

            case UpgradeId.MoveSpeed:
                Display.sprite = MoveSpeedImage;
                SubTitle.color = Color.green;
                InBackGround.sprite = InBackGroundGreen;
                float currentMoveSpeed = GameManager.Instance.PlayerSpeed;
                return $"MoveSpeed {currentMoveSpeed} => <color=#00FF00>{currentMoveSpeed + 1}</color>";
            case UpgradeId.JumpForce:
                Display.sprite = JumpForceImage;
                SubTitle.color = Color.green;
                InBackGround.sprite = InBackGroundGreen;
                float currentJumpForce = GameManager.Instance.PlayerJumpForce;
                return $"Jump {currentJumpForce} => <color=#00FF00>{currentJumpForce + 33}</color>"; 
            case UpgradeId.MaxHp:
                Display.sprite = MaxHpImage;
                SubTitle.color = Color.green;
                InBackGround.sprite = InBackGroundGreen;
                float currentMaxHp = GameManager.Instance.PlayerMaxHp;
                return $"MaxHp {currentMaxHp} => <color=#00FF00>{currentMaxHp + 10}</color>";

            case UpgradeId.BasicAttack:
                Display.sprite = BasicAttackImage;
                SubTitle.color = Color.blue;
                InBackGround.sprite = InBackGroundBlue;
                return opt._currentLevel == 1 ? "Add a Bullet" : "Add a Bullet";

            case UpgradeId.IceOrb:
                Display.sprite = IceOrbImage;
                SubTitle.color = Color.blue;
                InBackGround.sprite = InBackGroundBlue;
                return opt._currentLevel == 0 ? "Get New Ice Orb \n The Ice Orb revolves." : "Ice Orb";

            case UpgradeId.Fireball:
                Display.sprite = FireballImage;
                SubTitle.color = Color.blue;
                InBackGround.sprite = InBackGroundBlue;
                return opt._currentLevel == 0 ? "Get New Fire Ball \n The Fire Ball attack." : "Fire Ball";

            case UpgradeId.FireWalk:
                Display.sprite = FireWalkImage;
                SubTitle.color = Color.blue;
                InBackGround.sprite = InBackGroundBlue;
                return opt._currentLevel == 0 ? "Get New Fire Walk \n There's a fire in your walk. " : "Fire Walk";
        }
        return "";
    }
} 