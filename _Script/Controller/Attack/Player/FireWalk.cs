using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireWalk : MonoBehaviour
{
    private float _damage = 0f;
    private float _minSizeX = 0.05f;
    private Vector3 _subOffset = new Vector3(0.0015f, 0f, 0.0015f);
    private Vector3 _addOffset = new Vector3(0.1f, 0f, 0.1f);
    private float _attackDelay = 0.3f;

    public LayerMask _enemyLayer;
    private List<Monster> _monsterList = new List<Monster>();

    public float GetFireWalkDamage => _damage;
    public float GetFireWalkDelay => _attackDelay;
    void Start()
    {
        _damage = (GameManager.Instance.PlayerAttackForce / 10) * GameManager.Instance.playerData._skillLevel._fireWalkLevel;
        transform.localScale += (_addOffset * GameManager.Instance.playerData._skillLevel._fireWalkLevel);
    }

    void Update()
    {
        transform.localScale -= _subOffset; //지속적으로 작아지게 하는 부분

        if(transform.localScale.x < _minSizeX)
        {
            Destroy(gameObject);
        }
    }
     
    private void OnTriggerStay(Collider other)
    {

        if (other.gameObject.GetComponent<Monster>() != null)
        {
            if (other.gameObject.GetComponent<Monster>().FireWalkTimer >= GetFireWalkDelay)
            {
                if (!other.gameObject.GetComponent<Monster>().GetIsDie)
                {
                    other.gameObject.GetComponent<Monster>().FireWalkTimer = 0f;
                    other.gameObject.GetComponent<Monster>().TakeDamage(GetFireWalkDamage, false);
                    PlayerSFXManager.Instance.FireWalk();
                }
            }
        } 
    }
}
