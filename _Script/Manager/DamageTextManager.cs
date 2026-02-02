using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageTextManager : MonoBehaviour 
{
    public static DamageTextManager Instance;
    public GameObject DamagePrefab;  // 프리팹 연결
    public Transform canvasRoot;        // World Space Canvas 연결

    //private Queue<HealthBar> pool = new Queue<HealthBar>();

    void Awake()
    {
        Instance = this;
    }

    public DamageText GetDamageText(Transform target,float x,  float y)
    {
        DamageText text;
         
        var obj = Instantiate(DamagePrefab, canvasRoot);
        text = obj.GetComponent<DamageText>();

        text.Init(target, new Vector3(x, y, 0)); 
        return text;
    } 

}
