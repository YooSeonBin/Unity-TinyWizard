using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData
{
    public float _hp = 100f;
    public float _maxHp = 100f;
    public float _gold = 0f;
    public float _level = 1f;
    public float _speed = 3f;
    public float _exp =0f;
    public float _criteriaExp=100f;
    public float _jumpForce =200f;
    public float _attackForce = 5f;
    public float _attackSpeed = 1f;
    public float _attackFlyingSpeed = 5f;
    public float _attackRadius = 5f;
    public float _dashDelay = 10f;
    public float _dashTime = 1f;
    public PlayerStatus _status;
    public GameObject _obj;

    // 강화 레벨

    // TODO Level class 따로 빼서 관리 

    public PlayerSkill _skillLevel;

    public PlayerData(
            GameObject _obj,
            PlayerSkill _skillLevel,
            PlayerStatus _status = 0 ) //초기값
    { 
        this._status = _status;
        this._obj = _obj;
        this._skillLevel = _skillLevel; 
    }

    public float PlayerHpSet
    {
        set { this._hp = value; }
    }

    public float PlayerHpMinusSet
    {
        set { this._hp -= value; }
    }
    public float PlayerMaxHpSet
    {
        set { this._maxHp = value; }
    }
    public float PlayerGoldSet
    {
        set { this._gold = value; }
    }
    public float PlayerLevelSet
    {
        set { this._level = value; } 
    }
    public float PlayerExpSet
    {
        set { this._exp = value; }
    }
    public float PlayerCriteriaExpSet
    {
        set { this._criteriaExp = value; }
    }
    public float PlayerSpeedSet
    {
        set { this._speed = value; }
    }
    public float PlayerJumpForceSet
    {
        set { this._jumpForce = value; }
    }
    public float PlayerAttackForceSet
    {
        set { this._attackForce = value; }
    }
    public float PlayerAttackSpeedSet
    {
        set { this._attackSpeed = value; }
    }
    public float PlayerAttackFlyingSpeedSet
    {
        set { this._attackFlyingSpeed = value; }
    }
    public float PlayerAttackRadiusSet
    {
        set { this._attackRadius = value; }
    }

    public PlayerStatus PlayerStatusSet
    {
        set { this._status = value; }
    }
    public PlayerSkill PlayerSkillLevelSet
    {
        set { this._skillLevel = value; }
    }
}

