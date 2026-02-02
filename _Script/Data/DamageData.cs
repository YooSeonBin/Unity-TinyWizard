using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageData
{
    public float damage;        // 데미지량
    public Vector3 hitPoint;    // 피격 지점
    public Vector3 hitDirection;// 피격 방향
    public string attackerTag;  // 공격자 종류("Goblin", "Orc", "Boss" 등)
}
