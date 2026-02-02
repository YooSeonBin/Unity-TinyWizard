using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;

public enum State
{
    Idle,
    Move,
    Return,
    Attack
}
public class Monster : MonoBehaviour
{
    private float _maxHP;
    private float _currentHp;
    private HealthBar _healthBar;

    private Animator _animator;
    private float _hitDelay = 0.4f;
    private bool isHit = false;
    private bool isDie = false;

    private GameObject ExpCoin;
    private float _exp;

    private GameObject HealthPotion;

    private float _hitTimer;
    private float _hitAllowTime = 0.1f;
    private float _hitAnimTimer;
    private float _hitAnimAllowTime = 1f;
    private float _fireWalkTimer;
    private float _damageX = 0f;
    private float _damageY = 1.3f;
    public bool GetIsHit => isHit;
    public bool GetIsDie => isDie;

    private float _golemAddY = 3f;

    public float FireWalkTimer
    {
        get { return _fireWalkTimer; }
        set { _fireWalkTimer = value; }
    }

    protected void StartSet() // enemy의 체력바를 세팅
    {

        if (transform.GetComponent<GolemController>() != null)
        {
            _healthBar = HealthBarManager.Instance.GetHealthBar(transform, 1f + _golemAddY);
            _healthBar.gameObject.SetActive(true);
        }
        else
        {
            _healthBar = HealthBarManager.Instance.GetHealthBar(transform, 1f);
            _healthBar.gameObject.SetActive(false);
        }
    }

    protected virtual void Update()
    {
        _hitTimer += Time.deltaTime;
        _hitAnimTimer += Time.deltaTime;
        _fireWalkTimer += Time.deltaTime;
    }


    public void Setting(float maxHp, Animator animator, GameObject expCoin, float exp, GameObject healthPotion)
    {
        _maxHP = maxHp;
        _currentHp = maxHp;
        _animator = animator;
        ExpCoin = expCoin;
        _exp = exp;
        HealthPotion = healthPotion;
    } // enemy 각각의 값들을 받아온다.
    public void HpReset()
    {
        _currentHp = _maxHP;
        _healthBar.SetHealth(_currentHp, _maxHP);
    } // 복귀 기능이 존재하는 enemy의 경우 체력회복

    public void TakeDamage(float damage, bool useHit = true) //플레이어에 의해 받은 공격을 처리하는 부분
    {

        if (damage <= 0) return;

        _currentHp -= damage;
        if (_currentHp <= 0) // 체력이 0이하가 될 경우
        {
            Destroy(gameObject, 2f);


            if (transform.GetComponent<GolemController>() != null) //enemy에 따라 다른 오디오 출력
            {
                transform.GetComponent<AudioSource>().clip = MonsterSFXManager.Instance._golemDeath;
                transform.GetComponent<AudioSource>().Play();
            }
            else
            {
                transform.GetComponent<AudioSource>().clip = MonsterSFXManager.Instance._enemyDeath;
                transform.GetComponent<AudioSource>().Play();
            }

            transform.GetComponent<Collider>().enabled = false;
            gameObject.layer = 0;

            _currentHp = 0;
            _healthBar.gameObject.SetActive(false);
            _animator.SetTrigger("Die");

            // exp 코인 생성 (죽자마자)
            GameObject obj = Instantiate(ExpCoin, transform.position + Vector3.right, Quaternion.identity, GameObject.Find("ItemStorage").transform);
            obj.GetComponent<ExpCoin>().SetData(_exp);
            HealthPotionDrop();

            Die();
        }
        else
        {
            _healthBar.SetHealth(_currentHp, _maxHP);
            _healthBar.gameObject.SetActive(true); // 체력바 활성화 

            if (useHit) // 장판 지속딜 스킬은 hit 애니메이션 안보여주려고
            {
                if (transform.GetComponent<GolemController>() != null) // enemy에 상태에 따른 enemy별 오디어 출력 및 애니메이션 출력
                {
                    if (transform.GetComponent<GolemController>().EnemyState != State.Attack)
                    {
                        if (_hitAnimTimer > _hitAnimAllowTime)
                        {
                            transform.GetComponent<AudioSource>().clip = MonsterSFXManager.Instance._golemHit;
                            transform.GetComponent<AudioSource>().Play();
                            _animator.SetTrigger("Hit");
                            Hit();
                            _hitAnimTimer = 0f;
                        }
                    }
                }
                else if (transform.GetComponent<MimicController>() != null)
                {
                    if (transform.GetComponent<MimicController>().EnemyState != State.Attack)
                    {
                        if (_hitAnimTimer > _hitAnimAllowTime)
                        {
                            transform.GetComponent<AudioSource>().clip = MonsterSFXManager.Instance._enemyHit;
                            transform.GetComponent<AudioSource>().Play();
                            _animator.SetTrigger("Hit");
                            Hit();
                            _hitAnimTimer = 0f;
                        }
                    }
                }
                else
                {
                    if (_hitAnimTimer > _hitAnimAllowTime)
                    {
                        transform.GetComponent<AudioSource>().clip = MonsterSFXManager.Instance._enemyHit;
                        transform.GetComponent<AudioSource>().Play();
                        _animator.SetTrigger("Hit");
                        Hit();
                        _hitAnimTimer = 0f;
                    }
                }

            }
        }

        if (_hitTimer < _hitAllowTime) // 데미지 출력시 겹쳐보이지 않게
        {
            _damageX += 0.1f;
            _damageY += 0.1f;
        }
        else
        {
            _damageX = 0f;
            _damageY = 1.3f;
        }
        _hitTimer = 0f;


        if (transform.GetComponent<GolemController>() != null)
        {
            DamageText _damageText = DamageTextManager.Instance.GetDamageText(transform, _damageX, _damageY + _golemAddY);
            _damageText.SetDamageText(damage);
        }
        else
        {
            DamageText _damageText = DamageTextManager.Instance.GetDamageText(transform, _damageX, _damageY);
            _damageText.SetDamageText(damage);
        }
    }

    void HealthPotionDrop() //체력포션 드랍
    {
        System.Random ran = new System.Random();
        int ranValue = ran.Next(0, 10); // 10%

        if (ranValue == 0)
        {
            Instantiate(HealthPotion, transform.position - Vector3.right, Quaternion.identity, GameObject.Find("ItemStorage").transform);
        }
    }

    private void Die() //enemy 사망 체크
    {
        isDie = true;
    }
    private void Hit() //hit 애니메이션 출력 딜레이
    {
        isHit = true;
        StartCoroutine(HitWait());
    }

    IEnumerator HitWait()
    {
        yield return new WaitForSeconds(_hitDelay);
        isHit = false;
    }
}
