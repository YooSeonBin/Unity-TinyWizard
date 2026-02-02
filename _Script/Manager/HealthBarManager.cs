using UnityEngine;
using System.Collections.Generic;

public class HealthBarManager : MonoBehaviour
{
    public static HealthBarManager Instance;
    public GameObject healthBarPrefab;  // 프리팹 연결
    public Transform canvasRoot;        // World Space Canvas 연결

    //private Queue<HealthBar> pool = new Queue<HealthBar>();

    void Awake()
    {
        Instance = this;
    }

    public HealthBar GetHealthBar(Transform target, float y)
    {
        HealthBar bar;

        var obj = Instantiate(healthBarPrefab, canvasRoot);
        bar = obj.GetComponent<HealthBar>();

        bar.Init(target, new Vector3(0, y, 0)); // 머리 위로 1만큼 띄우기
        return bar;
    }

    public void ReturnHealthBar(HealthBar bar)
    {
        bar.gameObject.SetActive(false);
    }
}
