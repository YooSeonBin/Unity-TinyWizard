using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GolemAttack1Ground : MonoBehaviour
{
    private float _damage;
    private float _radius;
    public LayerMask _playerLayer;
    // Start is called before the first frame update
    void Start()
    {
        _radius = gameObject.transform.localScale.x/2; // 범위 반지름 구하기
    }

    public float Damage
    {
        get { return _damage; }
        set { _damage = value; } 
    }
     
    public void Destroy() //돌이 닿으면 호출되는 함수 , 닿을시 반원내있는 대상에게 데미지 주기(플레이어 타겟)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _radius, _playerLayer);

        if (colliders.Length > 0)
        {
            foreach (Collider collider in colliders)
            { 
                DamageData data = new DamageData
                {
                    damage = _damage,
                    hitPoint = Vector3.zero,
                    hitDirection = Vector3.zero,
                    attackerTag = gameObject.tag
                };

                collider.gameObject.GetComponent<PlayerHitHandler>()?.PlayerHit(data);
            }
        }
        Destroy(gameObject);
    }
}
