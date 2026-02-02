using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpUI : MonoBehaviour
{
    public Transform ChoiceContainer;     // 카드들이 들어갈 부모 오브젝트
    public GameObject CardPrefab;         // 카드 프리팹 

    // -----------------------------
    // ⭐ LevelUpManager에서 호출하는 함수
    // -----------------------------
    public void Show(List<UpgradeData> options)
    { 
        // 기존 카드 제거
        foreach (Transform child in ChoiceContainer) //전부제거
            Destroy(child.gameObject);

        // 옵션 갯수만큼 카드 생성
        foreach (var option in options)
        {
            GameObject cardObj = Instantiate(CardPrefab, ChoiceContainer);

            // 카드 UI 세팅
            UpgradeCardUI ui = cardObj.GetComponent<UpgradeCardUI>();
            ui.Setup(option, this);
        }

        // UI 활성화
        gameObject.SetActive(true);
    }

    // -----------------------------
    // ⭐ 카드에서 호출하는 선택 함수
    // -----------------------------
    public void Select(UpgradeData opt)
    {
        UISoundManager.Instance.BasicClickPlay();

        LevelUpManager.Instance.OnSelectUpgrade(opt);
        gameObject.SetActive(false);  // 선택 후 UI 닫기
    }
}
