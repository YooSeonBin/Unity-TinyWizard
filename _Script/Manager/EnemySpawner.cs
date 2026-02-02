
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private GameObject Player;

    //슬라임
    public GameObject Slime;
    private float _slimeSpawnRadius = 10f; // 플레이어 주변 스폰 반경
    private float _slimeSpawnInterval = 1.5f; // 생성주기

    //거북이
    public GameObject Turtle;
    private float _turtleSpawnRadius = 10f; // 플레이어 주변 스폰 반경
    private float _turtleSpawnInterval = 3.5f; // 생성주기

    //미믹
    public GameObject Mimic;
    private float _mimicSpawnRadius = 25f; // 플레이어 주변 스폰 반경
    //private float _golemSpawnInterval = 5.5f; // 생성주기
    private bool isSpawn = false;

    //골렘
    public GameObject Boss;
    private float _bossSpawnRadius = 40f; // 플레이어 주변 스폰 반경 


    //공용
    private float _minRadius = 3f;
    private float _maxRadius = 7f;
    private float _minusMinRadius = -7f;
    private float _minusMaxRadius = -3f;
      
    private GameObject _enemyParent; 
    private GameObject _bossParent;
    public GameObject _worldSpaceCanvas;

    public GameObject mapObject;   // 인스펙터에서 맵 오브젝트 드래그

    private Collider mapCollider;

    private float _playLevel;
    private bool isBossShow = false;


    void Start()
    {
        _enemyParent = new GameObject("Enemys"); 
        _bossParent = new GameObject("Boss");
        Player = GameManager.Instance.playerData._obj;
        mapCollider = mapObject.GetComponent<Collider>();

        _playLevel = GameManager.Instance.playerData._level;

        StartCoroutine(MobSpawn(Slime, _slimeSpawnInterval, _slimeSpawnRadius));

        StartCoroutine(MobSpawn(Turtle, _turtleSpawnInterval, _turtleSpawnRadius));

    }

    void Update()
    {
        if (GameManager.Instance.isGameClear || GameManager.Instance.isGameEnd) return;

        if (_playLevel != GameManager.Instance.playerData._level)
        {
            _playLevel = GameManager.Instance.playerData._level;
            isSpawn = true;
        }

        if (GameManager.Instance.MimicCount < 3)
        {
            if (GameManager.Instance.playerData._level % 3 == 0) //미믹은 플레이어 레벨이 3의 배수마다 소환
            {
                if (isSpawn)
                {
                    StartCoroutine(MobSpawn(Mimic, 0f, _mimicSpawnRadius));
                }
                isSpawn = false;
            }
        }
        if(GameManager.Instance.playerData._level == 10)  //플레이어 레벨 10 달성시 보스 소환
        {
            if (!isBossShow)
            {
                StartCoroutine(MobSpawn(Boss, 0f, _bossSpawnRadius));
                BGMManager.Instance.BossBgmPlay();
                foreach (Transform child in _enemyParent.transform) // 골렘소환시 맵에 있는 몬스터 전부 Die
                {
                    if (child.name != "Golem")
                    {
                        if (!child.gameObject.GetComponent<Monster>().GetIsDie)
                            child.gameObject.GetComponent<Monster>().TakeDamage(10000);
                    }
                } 
                isBossShow = true; 
            }
        }
    } 

    IEnumerator MobSpawn(GameObject Mob, float interval, float radius)
    {

        float intervalStep = 0f;

        if (Mob.name == "Slime" || Mob.name == "Turtle")
        {
            if (Mob.name == "Slime")
                intervalStep = (float)GameManager.Instance._totLevel / 10 < 1 ? (float)GameManager.Instance._totLevel / 10 : 1;
            else if (Mob.name == "Turtle")
                intervalStep = (float)GameManager.Instance._totLevel / 10 < 2 ? (float)GameManager.Instance._totLevel / 10 : 2;

            yield return new WaitForSeconds(interval - intervalStep); //소환주기 조절
        }

        Vector3 spawnPosition = GetValidSpawnPosition(radius);

        // 맵 안에서만 생성
        if (IsInsideMap(spawnPosition))
        {
            if (!isBossShow) //보스가 소환되지 않은 상태
            {
                GameObject obj = Instantiate(Mob, spawnPosition, Quaternion.identity);

                if (Mob.name == "Slime" || Mob.name == "Turtle")
                    obj.transform.parent = _enemyParent.transform;
                else if (Mob.name == "Mimic")
                    obj.transform.parent = _enemyParent.transform; 
                else
                    obj.transform.parent = _bossParent.transform;
            } 
        }

        if (Mob.name == "Slime" || Mob.name == "Turtle") // 일반 enemy 지속 소환
        { 
            if (!isBossShow)
                StartCoroutine(MobSpawn(Mob, interval, radius));
        }
    }

    // 플레이어 주변에서 "맵 안" 위치 하나 뽑기
    private Vector3 GetValidSpawnPosition(float radius)
    {
        Vector3 spawnPosition = Player.transform.position;
        int safety = 0;

        // 무한 루프 방지용
        while (safety < 20)
        {
            Vector3 randomDir = Random.insideUnitSphere * radius;
            randomDir.x = randomDir.x >= 0 ? Mathf.Clamp(randomDir.x, _minRadius, _maxRadius) : Mathf.Clamp(randomDir.x, _minusMaxRadius, _minusMinRadius);
            randomDir.y = 0;
            randomDir.z = randomDir.z >= 0 ? Mathf.Clamp(randomDir.z, _minRadius, _maxRadius) : Mathf.Clamp(randomDir.z, _minusMaxRadius, _minusMinRadius);

            spawnPosition = Player.transform.position + randomDir;

            if (IsInsideMap(spawnPosition))
                break;

            safety++;
        }

        return spawnPosition;
    }
    private bool IsInsideMap(Vector3 pos)
    {
        return mapCollider.bounds.Contains(pos);
    }
}
