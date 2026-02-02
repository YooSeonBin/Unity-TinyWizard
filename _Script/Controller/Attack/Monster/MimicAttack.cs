using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MimicAttack : MonoBehaviour
{

    public GameObject ChestMonster;


    private float _damage;
    private float _attack1AddDamage;
    private float _attack2AddDamage;

    void Start()
    {
        // 미믹 몬스터에서 미믹의 데미지를 가져온다.
        ChestMonster.GetComponent<MimicController>().ReturnDamageData(ref _attack1AddDamage, ref _attack2AddDamage);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && (int)ChestMonster.GetComponent<MimicController>().EnemyState == 3)
        {
            float tempDamage = 0;

            if (ChestMonster.GetComponent<MimicController>().Attack1) // 공격 1일때
            {
                tempDamage = ChestMonster.GetComponent<MimicController>().Damage + _attack1AddDamage;
            }

            if (ChestMonster.GetComponent<MimicController>().Attack2) // 공격 2일때
            {
                tempDamage = ChestMonster.GetComponent<MimicController>().Damage + _attack2AddDamage;
            }
             
            // 공격 방향 계산 (플레이어 쪽으로)
            Vector3 hitDir = (other.transform.position - transform.position).normalized;

            DamageData data = new DamageData
            {
                damage = tempDamage,
                hitPoint = Vector3.zero,
                hitDirection = hitDir,
                attackerTag = gameObject.tag
            };

            other.gameObject.GetComponent<PlayerHitHandler>()?.PlayerHit(data);
        }
    } 
}
