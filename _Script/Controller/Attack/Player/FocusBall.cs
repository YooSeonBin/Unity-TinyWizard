using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FocusBall : MonoBehaviour
{

    public LayerMask _enemyLayer;
    private Rigidbody _rb;
    private float _damage = 1f;
    private float _speed = 7f;
    private float _turnSpeed = 4f;

    private bool isRest = true;
    private bool isSense = false;
    private bool isReturn = false;

    private Vector3 _offset;

    private float _detectionTimer;
    private float _enemyDetectionInterval = 0.2f;

    private Collider _shortEnemy;

    private float _pauseTime = 0.3f; // 겹친이후 직진 시간
    private float _upwardBoost = 0.5f; // y축 값
    private bool _locked = false; // 락상태

    void Start()
    {
        _rb = gameObject.GetComponent<Rigidbody>();
    }

    public void SetOffset(Vector3 offset) {
        _offset = offset;

    }

    void Update()
    {
        _detectionTimer += Time.deltaTime;

        if (isRest && !isReturn)
        {
            transform.position = GameManager.Instance.playerData._obj.transform.position + _offset;
            _rb.velocity = Vector3.zero;
        }


        if (_detectionTimer >= _enemyDetectionInterval)
        {
            EnemyDetection();
            _detectionTimer = 0f;
        }

        float distance = Vector3.Distance(GameManager.Instance.playerData._obj.transform.position + _offset, _rb.position);

        if (distance > 10f)
        {
            isReturn = true;
        }

        if (isReturn && !isSense)
        {
            _rb.velocity = Vector3.zero;

            Vector3 dir = ((GameManager.Instance.playerData._obj.transform.position + _offset) - _rb.position).normalized;

            transform.position += dir * (_speed*1.5f) * Time.deltaTime; 

            if(distance < 0.2f)
            {
                isReturn = false;
            }
             
        }
    }
    void FixedUpdate()
    {
        if (_shortEnemy == null) return;

        if (isSense)
        {
            float distance = Vector3.Distance(_shortEnemy.transform.position, _rb.position);

            Vector3 targetDir;
            if(distance < 1f)
                targetDir = (_shortEnemy.transform.position - _rb.position).normalized;
            else
                targetDir = (_shortEnemy.transform.position+new Vector3(0f,1f,0f) - _rb.position).normalized;

            Quaternion targetRot = Quaternion.LookRotation(targetDir);
            Quaternion newRot = Quaternion.RotateTowards(
                _rb.rotation,
                targetRot,
                _turnSpeed * Time.fixedDeltaTime
            );

            _rb.MoveRotation(newRot);
            _rb.velocity = _rb.rotation * targetDir * _speed;
        }
    }


    void EnemyDetection()
    {
        if (_locked) return;

        Collider[] colliders = Physics.OverlapSphere(
            GameManager.Instance.playerData._obj.transform.position,
             GameManager.Instance.PlayerAttackRadius,
            _enemyLayer
        );

        if (colliders.Length == 0)
        {
            _shortEnemy = null;

            if (isSense)
            {
                isRest = true;
                isReturn = true;
                isSense = false;
            }
            else if (isReturn)
            {
                isRest = true;
                isReturn = true;
                isSense = false;
            }

            return;
        }

        _shortEnemy = colliders
            .OrderBy(c => Vector3.Distance(transform.position, c.transform.position))
            .First();

        isRest = false;
        isReturn = false;
        isSense = true;
    }

    private void OnTriggerEnter(Collider other)
    { 
        if (other != _shortEnemy || (other.CompareTag("Ground") && isSense))
            return;
         
        if (other.gameObject.GetComponent<Monster>() != null)
        {
            if (!other.gameObject.GetComponent<Monster>().GetIsDie)
                other.gameObject.GetComponent<Monster>().TakeDamage(_damage, false);
        } 
         
        if (!_locked)
            StartCoroutine(HomingPause());
    }

    private IEnumerator HomingPause()
    {
        _locked = true;
         
        bool prevSense = isSense;
        isSense = false;

        Vector3 dir = _rb.velocity.sqrMagnitude > 0.0001f
            ? _rb.velocity.normalized
            : transform.forward;      // 혹시 정지 상태면 forward 사용


        dir.x *= 1.5f;
        dir.z *= 1.5f;
        dir.y = Mathf.Abs(dir.y) + _upwardBoost; // y를 위쪽으로, 음수 방지 + 보정
        dir = dir.normalized;

        _rb.velocity = dir * _speed;

        yield return new WaitForSeconds(_pauseTime);
         
        isSense = prevSense;
        _locked = false;
    }

}
