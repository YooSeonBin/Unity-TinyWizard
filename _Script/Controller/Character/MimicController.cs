using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MimicController : Monster
{

    private float _speed = 3.5f;
    private float _damage = 5f;
    private float _maxHp = 20f;
    private float _exp = 10f;
    private float _turnSpeed = 4f;

    private State _enemyState;
    private State _tempState;

    private Vector3 _startPosition;

    public GameObject ExpCoin;
    public GameObject HealthPotion;

    private Rigidbody _rb;
    private Collider _cd;
    private Animator _animator;

    private float _sensingRadius = 6f;
    private float _overRadius = 10f;


    private bool isAttack1 = false;
    private float _attack1Delay = 2f;
    private float _attack1Radius = 0.7f;
    private float _attack1AddDamage = 5f;

    private bool isAttack2 = false;
    private float _attack2Delay = 4f;
    private float _attack2Radius = 1.1f;
    private float _attack2AddDamage = 3f;

    private float _attack1Timer = 0f;
    private float _attack2Timer = 0f;

    private bool isMove = false;
    private bool isReturn = false;

    public State EnemyState
    {
        get { return _enemyState; }
        set { _enemyState = value; }
    }

    public bool Attack1
    {
        get { return isAttack1; }
    }

    public bool Attack2
    {
        get { return isAttack2; }
    }
    public float Damage
    {
        get { return _damage; }
    }

    public void ReturnDamageData(ref float attack1AddDamage, ref float attack2AddDamage)
    {
        attack1AddDamage = _attack1AddDamage;
        attack2AddDamage = _attack2AddDamage;
    }

    void Start()
    {
        _enemyState = State.Idle;

        _rb = GetComponent<Rigidbody>();
        _cd = GetComponent<Collider>();
        _animator = GetComponent<Animator>();

        _maxHp += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.7f;
        _damage += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.7f;
        _speed += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.15f;
        _exp += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.5f;
        _startPosition = transform.position;

        Setting(_maxHp, _animator, ExpCoin, _exp, HealthPotion);
        base.StartSet();
    }
    protected override void Update()
    {
        if (GameManager.Instance.isGameClear || GameManager.Instance.isGameEnd) return;
        base.Update();

        _attack1Timer += Time.deltaTime;
        _attack2Timer += Time.deltaTime;

        // 1. 감지 센서 작동시켜서 거리 들어오면 따라오게 // 감지센서는 아니고 거리로만
        float distance = Vector3.Distance(GameManager.Instance.playerData._obj.transform.position, transform.position);

        // 복귀중이 아닐때 (이동중이거나 가만히 있을때)
        if (!isReturn && _sensingRadius > distance)
        {
            isMove = true;
            isReturn = false;

        }

        // 이동중일때 감지거리에서 멀어지면 리스폰 자리로 복귀시키기 위함
        if (isMove && _overRadius < distance)
        {
            isMove = false;
            isReturn = true;
        }

        if (_enemyState == State.Idle || _enemyState == State.Move)
        {
            Vector3 target = new Vector3(GameManager.Instance.playerData._obj.transform.position.x, transform.position.y + 0.01f, GameManager.Instance.playerData._obj.transform.position.z);

            transform.LookAt(target);
        }

        //이동
        if (isMove && _enemyState != State.Attack)
        {
            _enemyState = State.Move;

            if (!GetIsDie && !GetIsHit)
            {
                Vector3 dir = (GameManager.Instance.playerData._obj.transform.position - transform.position).normalized;
                dir.y = 0;
                _rb.velocity = dir * _speed;
                _animator.SetFloat("Speed", _speed);

            }
            else
            {
                _rb.velocity = Vector3.zero;
                _animator.SetFloat("Speed", 0f);
                if (GetIsDie)
                {
                    gameObject.layer = 0;
                    //_rb.useGravity = false;
                    _cd.isTrigger = true;
                }
            }
        }

        //복귀
        if (isReturn)
        {
            _enemyState = State.Return;

            float startDist = Vector3.Distance(_startPosition, transform.position);

            if (!GetIsDie && !GetIsHit)
            {
                if (startDist > 0.2f)
                {
                    Vector3 dir = (_startPosition - transform.position).normalized;
                    dir.y = 0;
                    _rb.velocity = dir * _speed;
                    _animator.SetFloat("Speed", _speed);
                    HpReset();
                    _rb.useGravity = false;
                    _cd.isTrigger = true;
                    transform.LookAt(_startPosition);
                }
                else
                {
                    _enemyState = State.Idle;
                    isReturn = false;
                    _rb.useGravity = true;
                    _cd.isTrigger = false;
                    _rb.velocity = Vector3.zero;
                    _animator.SetFloat("Speed", 0f);
                }
            }


        }
        // 2. 어택 1
        if (!isReturn && _attack1Radius >= distance && _enemyState != State.Attack) // 복귀상태가 아니며 어택 1 거리에 들어왔을때
        {
            if (_attack1Delay <= _attack1Timer)
            {
                _enemyState = State.Attack;

                _rb.velocity = Vector3.zero;

                _attack1Timer = 0f;

                isAttack1 = true;
                _animator.SetTrigger("Attack1");
            }
        }

        if (!isReturn && _attack2Radius >= distance && _enemyState != State.Attack)
        {
            if (_attack2Delay <= _attack2Timer)
            {
                _enemyState = State.Attack;

                _rb.velocity = Vector3.zero;

                _attack2Timer = 0f;

                isAttack2 = true;
                _animator.SetTrigger("Attack2");

            }
        }
    }
    void EndAttack()
    {
        _enemyState = _tempState;
        isAttack1 = false;
        isAttack2 = false;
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
        GameManager.Instance.MimicCount++;
        GameManager.Instance.MonsterCount++;
        GameManager.Instance.Score += 20;
        Destroy(gameObject);
    }

}
