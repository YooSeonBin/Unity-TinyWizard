
public enum UpgradeId
{
    Damage,         // 데미지 증가
    AttackSpeed,    // 공격속도 증가
    AttackRadius,   // 인식범위 증가
    MoveSpeed,      // 이동속도 증가
    JumpForce,      // 점프력 증가
    MaxHp,          // 최대체력 증가
    BasicAttack,    // 기본 공격
    IceOrb,         // 회전 빙결
    Fireball,       // 파이어볼
    FireWalk        // 불의걸음
}
public class UpgradeData
{
    public UpgradeId _id;
    public string _displayName;   // "데미지 증가" 같은 카드 제목
    public string _categoryName;  // "공격 스탯", "생존 스탯", "공격 스킬"

    public int _currentLevel = 0;
    public int _maxLevel = 5;

    public UpgradeData(UpgradeId id, string displayName, string categoryName, int currentLevel, int maxLevel)
    {
        _id = id;
        _displayName = displayName;
        _categoryName = categoryName;
        _currentLevel = currentLevel;
        _maxLevel = maxLevel;
    }

    public bool isUpgrade => _currentLevel < _maxLevel;

    // 실제 PlayerData에 반영
    public void Apply()
    {
        if (!isUpgrade) return;

        _currentLevel++;

        switch (_id)
        {
            //  공격 스탯 (max 5) 
            case UpgradeId.Damage:
                // 증가량 1
                GameManager.Instance.PlayerAttackForce += 1;
                // 레벨업 1
                GameManager.Instance.PlayerStatDamage++;
                break;

            case UpgradeId.AttackSpeed:
                // 증가량 0.5
                GameManager.Instance.PlayerAttackSpeed += 0.5f;
                // 레벨업 1
                GameManager.Instance.PlayerStatAttackSpeed++;
                break;

            case UpgradeId.AttackRadius:
                // 증가량 0.5
                GameManager.Instance.PlayerAttackRadius += 0.5f;
                // 레벨업 1
                GameManager.Instance.PlayerStatAttackRadius++;
                break;

            //  생존 스탯 (max 5) 
            case UpgradeId.MoveSpeed:
                // 증가량 1
                GameManager.Instance.PlayerSpeed += 1;
                // 레벨업 1
                GameManager.Instance.PlayerStatSpeed++;
                break;

            case UpgradeId.JumpForce:
                // 증가량 33
                GameManager.Instance.PlayerJumpForce += 33;
                // 레벨업 1
                GameManager.Instance.PlayerStatJumpForce++;
                break;

            case UpgradeId.MaxHp:
                // 증가량 10
                GameManager.Instance.PlayerMaxHp += 10;
                // 레벨업 1
                GameManager.Instance.PlayerStatMaxHp++;

                // 필요하면 체력도 같이 채워주고 싶으면:
                // player.PlayerHpSet = player._hp + 10f;
                break;

            //  공격 스킬 (각각 max 5) 
            case UpgradeId.BasicAttack:
                // 증가량은 스킬쪽에서 지정
                // 레벨업 1
                GameManager.Instance.PlayerSkillBasicAttack++;
                break;

            case UpgradeId.IceOrb:
                // 증가량은 스킬쪽에서 지정
                // 레벨업 1
                GameManager.Instance.PlayerSkillIceOrb++;
                break;

            case UpgradeId.Fireball:
                // 증가량은 스킬쪽에서 지정
                // 레벨업 1
                GameManager.Instance.PlayerSkillFireBall++;
                break;

            case UpgradeId.FireWalk:
                // 증가량은 스킬쪽에서 지정
                // 레벨업 1
                GameManager.Instance.PlayerSkillFireWalk++;
                break;
        }
    }
}

