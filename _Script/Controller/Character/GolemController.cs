using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class GolemController : Monster
{

    private float _speed = 3.5f;
    private float _damage = 10f;
    private float _maxHp = 500f;
    private float _exp = 150f;
    private float _turnSpeed = 4f;

    private State _enemyState;
    private State _tempState;

    private Vector3 _startPosition;

    public GameObject ExpCoin;
    public GameObject HealthPotion;
    public GameObject Attack1Rock;
    public GameObject RockTarget;
    public GameObject GolemLeftArm;
    public GameObject GolemRightArm;
    public GameObject Attack3Telegraph;

    private Rigidbody _rb;
    private Collider _cd;
    private Animator _animator;

    private float _sensingRadius = 100f;
    //private float _overRadius = 10f;


    private bool isAttack1 = false;
    private float _attack1Delay = 10f;
    private float _attack1Radius = 5f;
    private float _attack1AddDamage = 10f;

    private bool isAttack2 = false;
    private float _attack2Delay = 1f;
    private float _attack2Radius = 2f;
    private float _attack2AddDamage = 3f;
     
    private bool isAttack3 = false;
    private float _attack3Delay = 5f;
    private float _attack3Radius = 15f;
    private float _attack3AddDamage = 7f;
    private Vector3 _attack3Destination;
     
    private bool isAttackLook = false;

    private float _attack1Timer = 0f;
    private float _attack2Timer = 0f;
    private float _attack3Timer = 0f;

    private bool isMove = false;
    //private bool isReturn = false;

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

    public bool Attack3
    {
        get { return isAttack3; }
    }
    public float Damage
    {
        get { return _damage; }
    }

    public void ReturnDamageData(ref float damage, ref float attack1AddDamage, ref float attack2AddDamage, ref float attack3AddDamage)
    {
        damage = _damage;
        attack1AddDamage = _attack1AddDamage;
        attack2AddDamage = _attack2AddDamage;
        attack3AddDamage = _attack3AddDamage;
    }//스킬 스크립트에 전달하는 함수

    void Start()
    {
        _enemyState = State.Idle;

        _rb = GetComponent<Rigidbody>();
        _cd = GetComponent<Collider>();
        _animator = GetComponent<Animator>();

        //플레이어의 레벨에 따른 추가보정치
        _maxHp += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.7f;
        _damage += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.7f;
        _speed += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.15f;
        _exp += GameManager.Instance.PlayerLevel == 1 ? 0 : GameManager.Instance.PlayerLevel * 0.5f;
        _startPosition = transform.position;

        //부모클래스에 전달
        Setting(_maxHp, _animator, ExpCoin, _exp, HealthPotion);

        //체력바 활성화(부모)
        base.StartSet();
    }
    protected override void Update()
    {
        //게임 종료시 return을 통한 종료
        if (GameManager.Instance.isGameClear || GameManager.Instance.isGameEnd) return;

        //부모클래스 Update 활성화
        base.Update();

        //스킬 쿨타임
        _attack1Timer += Time.deltaTime;
        _attack2Timer += Time.deltaTime;
        _attack3Timer += Time.deltaTime;

        // 1. 감지 센서 작동시켜서 거리 들어오면 따라오게 // 감지센서는 아니고 거리로만
        float distance = Vector3.Distance(GameManager.Instance.playerData._obj.transform.position, transform.position);

        if (_sensingRadius > distance)
        {
            isMove = true; 
        }

        // 가만히 있거나 움직이는 상태, 공격시 바라볼 수 있는 경우일때 플레이어를 바라본다.
        if (_enemyState == State.Idle || _enemyState == State.Move || isAttackLook)
        {
            Vector3 target = new Vector3(GameManager.Instance.playerData._obj.transform.position.x, transform.position.y+0.01f, GameManager.Instance.playerData._obj.transform.position.z);

            transform.LookAt(target);
        }

        //이동 / 공격중이 아닐때
        if (isMove && _enemyState != State.Attack)
        {
            _enemyState = State.Move;

            //죽지않고 맞지 않은 경우 이동
            if (!GetIsDie && !GetIsHit)
            {
                Vector3 dir = (GameManager.Instance.playerData._obj.transform.position - transform.position).normalized;
                dir.y = 0;
                _rb.velocity = dir * _speed;
                _animator.SetFloat("Speed", _speed);

            }
            //죽거나 맞은 경우 이동 멈춤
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

        // 1. 어택 1 (돌 던지기)
        if (_attack1Radius >= distance && _enemyState != State.Attack) // 공격상태가 아니며 어택 1 거리에 들어왔을때
        {
            if (_attack1Delay <= _attack1Timer)
            { 
                _enemyState = State.Attack;

                _rb.velocity = Vector3.zero;
                _animator.SetFloat("Speed", 0);

                _attack1Timer = 0f;

                isAttack1 = true;
                _animator.SetTrigger("Attack1"); // 애니메이션에서 RockCreate 호출 및 RockShooting 호출
            }
        }
        // 2. 어택 2 (주먹질)
        if (_attack2Radius >= distance && _enemyState != State.Attack) // 공격상태가 아니며 어택 2 거리에 들어왔을때
        {
            if (_attack2Delay <= _attack2Timer)
            {
                GolemLeftArm.GetComponent<GolemAttack2>().Damage = _damage + _attack2AddDamage; //어택 2 스크립트에 데미지 전달

                _enemyState = State.Attack;

                _rb.velocity = Vector3.zero;
                _animator.SetFloat("Speed", 0);

                _attack2Timer = 0f;

                isAttack2 = true;
                _animator.SetTrigger("Attack2"); 
            }
        }

        // 3. 어택 3 (돌진) 
        if (_attack3Radius >= distance && _enemyState != State.Attack) // 공격상태가 아니며 어택 3 거리에 들어왔을때
        {
            if (_attack3Delay <= _attack3Timer)
            {
                Attack3Telegraph.SetActive(true);
                isAttackLook = true;
                _enemyState = State.Attack;

                _rb.velocity = Vector3.zero;
                _animator.SetFloat("Speed", 0);

                isAttack3 = true;
                _animator.SetTrigger("DashReady"); //애니메이션에 함수를 추가하여 DashReady와 DashStart를 호출
            }
        }

        // 3. 어택 3 (돌진 시작 및 종료)
        if (_attack3Destination != Vector3.zero) //DashStart가 호출될 경우 _attack3Destination 변수에 값이 들어가게 되면서 시작
        {
            isAttackLook = false;
            Vector3 dir = (_attack3Destination - transform.position).normalized;
            dir.y = 0;
            _rb.velocity = dir * _speed * 10;

            float dis = Vector3.Distance(_attack3Destination, transform.position);

            if (dis < 0.5f) //목적지와 가까워지면 종료
            {
                _rb.velocity = Vector3.zero;
                _animator.SetFloat("Speed", 0);
                _attack3Destination = Vector3.zero;
                StartCoroutine(DashEnd());
            }
        }
    }

    void EndAttack() // 애니메이션 마지막에 호출되는 함수 (초기화용)
    {
        _enemyState = State.Idle;
        isAttack1 = false;
        isAttack2 = false;
        isAttack3 = false;
    }

    GameObject rock;
    void RockCreate()
    {
        rock = Instantiate(Attack1Rock);
        rock.GetComponent<GolemAttack1Rock>().SetGolemRightArm = GolemRightArm; // 돌이 위치할 오른팔을 세팅

        GameObject rockTarget = Instantiate(RockTarget, GameManager.Instance.playerData._obj.transform.position, Quaternion.identity); // 돌이 도착할 Ground 생성
        rockTarget.GetComponent<GolemAttack1Ground>().Damage = _damage + _attack1AddDamage; // Ground쪽에 데미지 전달 (범위 내 위치할 경우 데미지적용이기 때문)
        rock.GetComponent<GolemAttack1Rock>().SetDestination = rockTarget; //돌의 목적지 설정
    }

    //애니메이션 호출 함수
    void RockShooting()
    {
        rock.GetComponent<GolemAttack1Rock>().IsAttack = true;
    }

    //애니메이션 호출 함수
    void DashStart()
    {
        _attack3Timer = 0f; 

        //골렘 대쉬 목적지 설정(플레이어 위치)
        _attack3Destination = GameManager.Instance.playerData._obj.transform.position;
        
        Attack3Telegraph.GetComponent<GolemAttack3Range>().SetDestination = _attack3Destination;
        Attack3Telegraph.GetComponent<GolemAttack3Range>().LockUp = true;
        MonsterSFXManager.Instance.GolemRushUse();
    }

    void DashReady()
    {
        //돌진 범위 표시
        Attack3Telegraph.SetActive(true);
    }

    IEnumerator DashEnd()
    {
        MonsterSFXManager.Instance.SoundStop();
        //대쉬 세팅 초기화
        yield return new WaitForSeconds(0.2f);
        _animator.SetTrigger("DashCancle");
        Attack3Telegraph.GetComponent<GolemAttack3Range>().SetDestination = Vector3.zero;
        Attack3Telegraph.GetComponent<GolemAttack3Range>().LockUp = false;
        Attack3Telegraph.SetActive(false);

        EndAttack();
    }

    private void OnCollisionStay(Collision collision) // 일반적인 몸빵
    {
        if (_enemyState != State.Attack)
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
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Chopped")) //맵 내 장애물(나무밑둥) 닿을 시 장애물 날아가게
        {
            float pushForce = 15f;
            Vector3 pushDir = collision.contacts[0].normal * -1;

            // 계산된 방향으로 힘 가하기
            // ForceMode.Impulse를 사용하면 즉각적인 충격 효과를 줍니다.
            collision.gameObject.tag = null;
            collision.gameObject.GetComponent<Rigidbody>().isKinematic = false;
            collision.gameObject.GetComponent<Rigidbody>().AddForce(pushDir * pushForce, ForceMode.Impulse);
            collision.gameObject.GetComponent<Collider>().isTrigger = true;



            Destroy(collision.gameObject,2f);
        }

        if (collision.gameObject.CompareTag("Player")) //플레이어 닿을 시
        {
            if (_enemyState == State.Attack)
            {
                if (isAttack3) //
                { 
                    float pushForce = 15f;
                    Vector3 pushDir = collision.contacts[0].normal * -1;
                    collision.gameObject.GetComponent<Rigidbody>().AddForce(pushDir * pushForce, ForceMode.Impulse);

                    // 실제 충돌 지점 가져오기
                    Vector3 hitPoint = collision.contacts[0].point;

                    // 공격 방향 계산 (플레이어 쪽으로)
                    Vector3 hitDir = (collision.transform.position - transform.position).normalized;

                    DamageData data = new DamageData
                    {
                        damage = _damage+ _attack3AddDamage,
                        hitPoint = hitPoint,
                        hitDirection = hitDir,
                        attackerTag = gameObject.tag
                    };

                    collision.gameObject.GetComponent<PlayerHitHandler>()?.PlayerHit(data);
                    MonsterSFXManager.Instance.GolemRushEnd();
                }
            }
        }

        if (collision.gameObject.CompareTag("Ladder")) // 벽 박을시 
        {
            if (isAttack3) // 돌진중일경우 멈춤
            {
                _rb.velocity = Vector3.zero;
                _animator.SetFloat("Speed", 0);
                _attack3Destination = Vector3.zero;
                StartCoroutine(DashEnd());
            }
        }
    }


    void Die()
    {
        GameManager.Instance.MonsterCount++;
        GameManager.Instance.Score += 200;
        GameManager.Instance.isGameClear = true;

        GameManager.Instance.ShowResultPanel();
        BGMManager.Instance.EndBgmPlay();
        //Destroy(gameObject);

        Time.timeScale = 0f;

    }

}
