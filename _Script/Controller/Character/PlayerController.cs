using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using static UnityEngine.GraphicsBuffer;

public class PlayerController : MonoBehaviour
{ 
    private Animator _animator;
    Rigidbody _rb;
    public Camera _camera;


    public GameObject _basicAttack;
    public GameObject _fireBall;
    public GameObject _fireBallGround;
    public GameObject _iceOrb;
    public GameObject _fireWalk;
    public GameObject _focusBall;
    public GameObject _dash;

    public LayerMask _enemyLayer;
    public LayerMask _fireWalkLayer;
    private float _enemyDetectionInterval = 0.2f;
    private float _fireWalkDefaultInterval = 1f;
    private float _fireWalkMinusInterval = 0.15f;
    private float _fireWalkInterval = 0f;
    private float _fireWalklevel = 0f;


    private float _attackTimer = 0f;
    private float _fireballTimer = 0f;
    private float _detectionTimer;
    private float _fireWalkTimer;
    private float _rotateTimer;

    private Collider _shortEnemy;
    private Collider[] _allEnemy;

    private GameObject _basicAttackParent;
    private GameObject _iceOrbParent;
    private GameObject _fireBallParent;
    private GameObject _fireWalkParent;

    private float _FixY = 35f; 

    private int _iceOrbLevel; 

    void Start()
    {
        _basicAttackParent = new GameObject("basicAttacks");
        _iceOrbParent = new GameObject("IceOrbStorage");
        _fireBallParent = new GameObject("fireBalls");
        _fireWalkParent = new GameObject("fireWalks");
        _animator = GetComponent<Animator>();
        _rb = gameObject.GetComponent<Rigidbody>();
        
        _iceOrbLevel = GameManager.Instance.playerData._skillLevel._IceOrbLevel;

        //GameObject obj1 = Instantiate(_focusBall);
        //obj1.GetComponent<FocusBall>().SetOffset(new Vector3(-0.7f, 1.4f, 0f));
        //GameObject obj2 = Instantiate(_focusBall);
        //obj2.GetComponent<FocusBall>().SetOffset(new Vector3(0f, 1.4f, 0f));
        //GameObject obj3 = Instantiate(_focusBall);
        //obj3.GetComponent<FocusBall>().SetOffset(new Vector3(0.7f, 1.4f, 0f));
    }


    // Update is called once per frame
    void Update()
    {

        if (GameManager.Instance.isGameEnd && _rotateTimer > -89.99f) //게임이 끝나고 플레이어가 쓰러지기 기다리는 시간
        {
            _rotateTimer -= 0.7f;

            transform.localRotation = Quaternion.Euler(_rotateTimer, 0f, 0f);

            if (_rotateTimer > -89.99f)
            {
                GameManager.Instance.ShowResultPanel();
                Time.timeScale = 0f;
            }
        }

        if (GameManager.Instance.isGameClear || GameManager.Instance.isGameEnd) return;

        _attackTimer += Time.deltaTime;
        _fireballTimer += Time.deltaTime;
        _detectionTimer += Time.deltaTime;
        _fireWalkTimer += Time.deltaTime; 

        Move();
        Jump();
        Dash();

        if (_detectionTimer >= _enemyDetectionInterval) //플레이어 감지거리 내에 있는 몬스터 
        {
            EnemyDetection();
            _detectionTimer = 0f;
        }

        float attackInterval = 1f / GameManager.Instance.PlayerAttackSpeed;

        if (_attackTimer >= attackInterval) //기본공격
        {
            TryAttack();
            _attackTimer = 0f;
        }

        if (GameManager.Instance.PlayerSkillFireBall > 0) //메테오 스킬
        { 
            _fireballTimer += Time.deltaTime;
            float fireballInterval = 3f / (GameManager.Instance.PlayerAttackSpeed / 5f); //공격속도에 따른 시간감소

            if (_fireballTimer >= fireballInterval)
            {
                FireBall(ref _fireballTimer); 
            }
        }

        if(_iceOrbLevel != GameManager.Instance.playerData._skillLevel._IceOrbLevel) //얼음보주의 레벨이 변경될 때에만 실행
        {
            _iceOrbLevel = GameManager.Instance.playerData._skillLevel._IceOrbLevel;
            IceOrb();
        }

        if(_fireWalklevel != GameManager.Instance.playerData._skillLevel._fireWalkLevel) //불꽃걸음의 레벨이 변경될 때에만 실행
        {
            _fireWalklevel = GameManager.Instance.playerData._skillLevel._fireWalkLevel;
            _fireWalkInterval = _fireWalkDefaultInterval - (_fireWalklevel * _fireWalkMinusInterval); //생성 주기 감소
        }

        if(GameManager.Instance.playerData._skillLevel._fireWalkLevel > 0 && _fireWalkTimer >= _fireWalkInterval)
        { 
            Collider[] colliders = Physics.OverlapSphere(transform.position, _fireWalk.transform.localScale.x/2, _fireWalkLayer); //플레이어를 기준으로 불꽃걸음의 갯수를 감지

            if (colliders.Length < 3) // 3개보다 적을시에만 생성
            {
                GameObject fireWalk = Instantiate(_fireWalk, new Vector3(transform.position.x, _FixY,transform.position.z), Quaternion.identity, _fireWalkParent.transform);

                _fireWalkTimer = 0f;
            }
        }

    }
    void IceOrb()
    { 
        foreach (Transform child in _iceOrbParent.transform) // 생성시 기존 보주 제거 
                Destroy(child.gameObject);

        int addAngle = 360 / _iceOrbLevel;
        int angle = 0;

        for(int i = 0; i< _iceOrbLevel; i++) //레벨에 맞춰 갯수 생성
        {
            GameObject obj = Instantiate(_iceOrb, transform.position, Quaternion.identity, _iceOrbParent.transform);
            Vector3 dir = new Vector3(
                Mathf.Cos((angle+(addAngle*i)) * Mathf.Deg2Rad),
                0,
                Mathf.Sin((angle+(addAngle*i)) * Mathf.Deg2Rad)
            );
            obj.transform.forward = dir;
            obj.GetComponent<AroundSkill>().SetData(dir);
        } 
    }
    void TryAttack()
    {
        if (_shortEnemy == null) return; //가까운 적이 없을 경우 공격 안함

        float distance = Vector3.Distance(transform.position, _shortEnemy.transform.position);
        if (distance > GameManager.Instance.PlayerAttackRadius)
        {
            _shortEnemy = null; // 범위 벗어나면 타겟 해제
            return;
        }

        Attack();
    }

    void Attack()
    {
        int basicAttackLevel = GameManager.Instance.playerData._skillLevel._basicAttacklLevel;

        Vector3 dir = (_shortEnemy.transform.position - transform.position).normalized;

        PlayerSFXManager.Instance.BasicAttack();

        if (basicAttackLevel == 1)
        {
            GameObject obj = Instantiate
                (_basicAttack,
                transform.position + (Vector3.up / 2) + dir * 0.5f
                , Quaternion.LookRotation(dir));
            obj.GetComponent<BasicAttack>().SetDirection(dir);
            obj.transform.parent = _basicAttackParent.transform;
            return;
        }
        float spreadAngle = basicAttackLevel <= 2 ? 10f : 30f;
        float angleStep = spreadAngle / (basicAttackLevel - 1);
        float startAngle = -spreadAngle / 2f;

        for(int i = 0; i<basicAttackLevel; i++) //기본공격의 레벨이 높을경우 탄환 갯수가 증가하는데 부채꼴로 날리기 위한 부분
        {
            float currentAngle = startAngle + angleStep * i;

            Vector3 rotatedDir = Quaternion.Euler(0, currentAngle, 0) * dir;

            GameObject obj = Instantiate(_basicAttack,
                transform.position + (Vector3.up / 2) + dir * 0.5f, Quaternion.identity);

            obj.GetComponent<BasicAttack>().SetDirection(rotatedDir);
        }
    }
    void FireBall(ref float _fireballTimer)
    {
        if (_allEnemy == null) return;
         
        int count = GameManager.Instance.PlayerSkillFireBall;

        Collider[] allEnemy = _allEnemy; 

        //TODO 파이어볼 레벨에 따라 갯수증가 범위증가 데미지증가
        for (int i = 0; i < count; i++) //메테오의 타겟이 가장 가까운 적이 아닌 범위안에 있는 적을 랜덤하게 타겟하기 위함
        {
            System.Random rand = new System.Random();
            int targetNumber = rand.Next(0, allEnemy.Length);
            Collider targetEnemy = allEnemy[targetNumber];

            if (targetEnemy != null)
            {
                float distance = Vector3.Distance(transform.position, targetEnemy.transform.position);
                if (distance > GameManager.Instance.PlayerAttackRadius)
                {
                    targetEnemy = null; // 범위 벗어나면 타겟 해제
                }

                if (targetEnemy != null)
                {
                    //allEnemy = allEnemy.Where(target => target != targetEnemy).ToArray();

                    GameObject fireBallGround = Instantiate(_fireBallGround, targetEnemy.transform.position, Quaternion.identity, _fireBallParent.transform);
                    // 캐릭터 정면 기준으로 회전한 방향 만들기
                    fireBallGround.transform.localScale += new Vector3(0.1f * count, 0, 0.1f * count);

                    System.Random random = new System.Random();
                    int addX = rand.Next(-1, 2);
                    int addY = rand.Next(-1, 2);

                    double ranX = random.NextDouble() + addX;
                    double ranZ = random.NextDouble() + addY;

                    // FireBall 생성
                    GameObject obj = Instantiate(
                        _fireBall,
                        fireBallGround.transform.position + new Vector3((float)ranX, 4.5f, (float)ranZ),
                        Quaternion.identity,
                        _fireBallParent.transform
                    );

                    obj.transform.localScale += new Vector3(0.1f * count, 0.1f * count, 0.1f * count);

                    Vector3 dir = (fireBallGround.transform.position - obj.transform.position).normalized;

                    obj.GetComponent<FireBall>().SetData(dir, fireBallGround);

                    obj.transform.parent = _fireBallParent.transform;

                    _fireballTimer = 0f;
                }
            }
        } 
    }

    void EnemyDetection()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, GameManager.Instance.PlayerAttackRadius, _enemyLayer);
        if (colliders.Length == 0)
        {
            _shortEnemy = null;
            return;
        }
        _allEnemy = colliders;
        _shortEnemy = colliders
            .OrderBy(c => Vector3.Distance(transform.position, c.transform.position))
            .First();
    }

    void Move()
    {
        _camera = Camera.main;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(h, 0, v).normalized;

        if (inputDir.magnitude > 0f )
        {
            GameManager.Instance.PlayerStatus = PlayerStatus.Move;
            _animator.SetFloat("Speed", GameManager.Instance.playerData._speed);

            // 카메라 기준 이동 방향 계산
            Vector3 camForward = _camera.transform.forward;
            Vector3 camRight = _camera.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDir = (camForward * v + camRight * h).normalized;

            // 캐릭터 회전 (카메라 기준 방향으로)
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);

            // 캐릭터 이동
            transform.position += moveDir * GameManager.Instance.playerData._speed * Time.deltaTime;
        }
        else
        {
            GameManager.Instance.PlayerStatus = PlayerStatus.Idle;
            _animator.SetFloat("Speed", 0f);
        }
    }


    void Jump()
    {
        if (GameManager.Instance.playerData._status == PlayerStatus.Idle || GameManager.Instance.playerData._status == PlayerStatus.Move)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (!GameManager.Instance.isJump) // 2단 점프 되지 못하도록
                {
                    GameManager.Instance.PlayerStatus = PlayerStatus.Jump;
                    GameManager.Instance.isJump = true;
                    _rb.AddForce(new Vector3(0, GameManager.Instance.playerData._jumpForce, 0));
                    _animator.SetTrigger("Jump");
                }
            }
        }
    }

    public void OnCollisionEnter(Collision collision) // 점프 초기화
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            GameManager.Instance.PlayerStatus = PlayerStatus.Idle;
            GameManager.Instance.isJump = false;
        }
    }

    void Dash()
    {
        if (!GameManager.Instance.isPlaying) return;

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (!SkillManager.Instance.isUseDash && SkillManager.Instance.isAbleDash)
            {
                GameManager.Instance.PlayerStatus = PlayerStatus.Dash;
                SkillManager.Instance.isUseDash = true;

                float currentSpeed = GameManager.Instance.PlayerSpeed;

                GameManager.Instance.PlayerSpeed *= 2;
                Instantiate(_dash, transform.position, Quaternion.identity);
                StartCoroutine(CoDash(currentSpeed)); 
            }
        }
    }

    IEnumerator CoDash(float currentSpeed)
    {
        yield return new WaitForSeconds(GameManager.Instance.playerData._dashTime);

        SkillManager.Instance.isUseDash = false;

        GameManager.Instance.PlayerSpeed = currentSpeed;

        SkillManager.Instance.isAbleDash = false;

        StartCoroutine(CoDashReady());
    }

    IEnumerator CoDashReady()
    {
        SkillManager.Instance.DashCoolTime(GameManager.Instance.playerData._dashDelay);

        yield return new WaitForSeconds(GameManager.Instance.playerData._dashDelay);

        SkillManager.Instance.isAbleDash = true;
    }

}
