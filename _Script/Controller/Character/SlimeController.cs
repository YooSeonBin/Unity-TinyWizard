using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeController : Monster
{
    private Animator _animator;
    private float _speed = 2f;
    private float _damage = 3f;
    private float _maxHp = 10f;
    private float _exp = 1f;

    public GameObject ExpCoin;
    public GameObject HealthPotion;

    Rigidbody _rb;
    Collider _cd;
     

    void Start()
    {
        _rb = GetComponent<Rigidbody>(); 
        _cd = GetComponent<Collider>();
        _animator = GetComponent<Animator>();
        _maxHp += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.7f;
        _damage += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.7f;
        _speed += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.15f;
        Setting(_maxHp, _animator, ExpCoin,_exp, HealthPotion);
        base.StartSet();
    }
    protected override void Update()
    {
        if (GameManager.Instance.isGameClear || GameManager.Instance.isGameEnd) return;

        base.Update();

        if (!GetIsDie && !GetIsHit)
        {
            Vector3 dir = (GameManager.Instance.playerData._obj.transform.position - transform.position).normalized;
            dir.y = 0;
            _rb.velocity = dir * _speed ;
            _animator.SetFloat("Speed", _speed);
        }
        else
        { 
            _rb.velocity = Vector3.zero;
            _animator.SetFloat("Speed", 0f);
            if (GetIsDie)
            {
                gameObject.layer = 0;
                _rb.useGravity = false;
                _cd.isTrigger = true;
            }
        }

        Vector3 target = new Vector3(GameManager.Instance.playerData._obj.transform.position.x, transform.position.y + 0.01f, GameManager.Instance.playerData._obj.transform.position.z);

        transform.LookAt(target);
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 실제 충돌 지점 가져오기
            Vector3 hitPoint = collision.contacts[0].point;

            // 공격 방향 계산 (플레이어 쪽으로)
            Vector3 hitDir = (collision.transform.position - transform.position).normalized;

            DamageData data = new DamageData
            {
                damage = _damage,
                hitPoint = hitPoint,
                hitDirection = hitDir,
                attackerTag = gameObject.tag
            };

            collision.gameObject.GetComponent<PlayerHitHandler>()?.PlayerHit(data);
        }


    }


    void Die()
    {
        GameManager.Instance.MonsterCount++;
        GameManager.Instance.Score += 3;
        Destroy(gameObject);
    }

}
