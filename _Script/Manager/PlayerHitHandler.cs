using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHitHandler : MonoBehaviour
{
    #region Singleton
    // * 싱글톤 패턴
    //- 객체의 인스턴스가 오직 1개인 코드 패턴
    //- 인스턴스를 전역적으로 공유한다.

    private static PlayerHitHandler s_instance = null; 


    public static PlayerHitHandler Instance
    {
        get
        {
            if (s_instance == null)
                return null;
            return s_instance;
        }
    }

    private void Awake()
    {
        if (s_instance == null)
        {
            s_instance = this; 
        } 

    }

    #endregion
    public float _invincibleTime = 0.5f; // 피격 후 무적 시간
    private bool _isInvincible = false;
    private Animator _animator;
    private HealthBar _healthBar;

    private float _hitTimer;
    private float _hitAllowTime = 0.1f;
    private float _damageX = 0f;
    private float _damageY = 2.7f;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _healthBar = HealthBarManager.Instance.GetHealthBar(transform, 2);
        _healthBar.SetHealth(GameManager.Instance.playerData._hp, GameManager.Instance.playerData._maxHp);
        _healthBar.SetHealthColor(Color.green);
    } 
    protected virtual void Update()
    {
        _hitTimer += Time.deltaTime; 
    }

    public void PlayerHit(DamageData data)
    {
        if (_isInvincible) return; // 무적 중이면 무시

        GameManager.Instance.PlayerHpMinus = data.damage;
        _healthBar.SetHealth(GameManager.Instance.playerData._hp, GameManager.Instance.playerData._maxHp);

        StartCoroutine(InvincibleCoroutine());
          
        if (_hitTimer < _hitAllowTime)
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

        DamageText _damageText = DamageTextManager.Instance.GetDamageText(transform, _damageX, _damageY);
        _damageText.SetDamageText(data.damage);
        _damageText.SetDamageTextColor(Color.black);

        if (GameManager.Instance.playerData._hp <= 0)
        {
            GameManager.Instance.isGameEnd = true;
            GameManager.Instance.ShowResultPanel();
            BGMManager.Instance.EndBgmPlay();
        }
    } 

    public void SetHealthBar(float _hp, float _maxHp)
    {
        _healthBar.SetHealth(_hp, _maxHp);
    }
    IEnumerator InvincibleCoroutine()
    {
        _isInvincible = true;
        yield return new WaitForSeconds(_invincibleTime);
        _isInvincible = false;
    }
    void Die()
    {
        _animator.SetTrigger("Die");
        GameManager.Instance.PlayerStatus = PlayerStatus.Die; 
    }
}
