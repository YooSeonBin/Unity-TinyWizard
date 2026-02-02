using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemAttack2 : MonoBehaviour
{
    private float _damage;

    public GameObject Golem;
    public GameObject Attack2Effect;

    public float Damage
    {
        get { return _damage; }
        set { _damage = value; }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            //골렘이 공격상태일 경우
            if (Golem.GetComponent<GolemController>().EnemyState == State.Attack)
            {
                //이펙트 생성
                GameObject obj = Instantiate(Attack2Effect,
                                            transform.position,
                                            Quaternion.identity);

                //1초뒤 삭제
                Destroy(obj, 1f);

                //공격상태가 아닐때 부딪히면 데미지를 주지 않기위해 넣음
                if (Golem.GetComponent<GolemController>().Attack2) 
                { 

                    DamageData data = new DamageData
                    {
                        damage = _damage,
                        hitPoint = Vector3.zero,
                        hitDirection = Vector3.zero,
                        attackerTag = gameObject.tag
                    };

                    other.gameObject.GetComponent<PlayerHitHandler>()?.PlayerHit(data);
                }
            }
        }
    }

    //void OnCollisionEnter(Collision collision)
    //{ 
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        if (Golem.GetComponent<GolemController>().EnemyState == State.Attack)
    //        {
    //            //if (isAttack1) // 돌던지기는 돌에서 하는걸로
    //            if (Golem.GetComponent<GolemController>().Attack2) // 주먹질 // 주먹에 줘야할듯...
    //            {
    //                float pushForce = 3f;
    //                Vector3 pushDir = collision.contacts[0].normal * -1;
    //                collision.gameObject.GetComponent<Rigidbody>().AddForce(pushDir * pushForce, ForceMode.Impulse);

    //                // 실제 충돌 지점 가져오기
    //                Vector3 hitPoint = collision.contacts[0].point;

    //                // 공격 방향 계산 (플레이어 쪽으로)
    //                Vector3 hitDir = (collision.transform.position - transform.position).normalized;

    //                DamageData data = new DamageData
    //                {
    //                    damage = _damage,
    //                    hitPoint = hitPoint,
    //                    hitDirection = hitDir,
    //                    attackerTag = gameObject.tag
    //                };

    //                collision.gameObject.GetComponent<PlayerHitHandler>()?.PlayerHit(data);
    //            } 
    //        }
    //    }
    //}
}
