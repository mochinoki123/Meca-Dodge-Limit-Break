using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ChangeSelect : MonoBehaviour
{
    [SerializeField] private List<GameObject> activeButton; //  最初にアクティブになっているボタン類
    [SerializeField] private List<GameObject> inactiveButton;   //  非表示のボタン類    
    [SerializeField] private GameObject inactiveCanvas; //  非表示のボタン類の親のオブジェクト

    private bool isActiveCanvas; 

    private void Start()
    {
        // 非表示中のボタン類の親オブジェクトの表示状態
        if (inactiveCanvas != null) isActiveCanvas = inactiveCanvas.activeSelf;
    }

    private void Update()
    {
        if (inactiveCanvas == null) return;
        // 非表示中のボタン類の親オブジェクトの表示状態の監視
        bool currentCanvas = inactiveCanvas.activeSelf;
        // 表示非表示の変更があったら
        if (currentCanvas != isActiveCanvas)
        {
            isActiveCanvas = currentCanvas;
            UpdateSelectable(currentCanvas);
        }
    }

    private void UpdateSelectable(bool isInActiveCanvas)
    {
        if (isInActiveCanvas)
        {
            SetListActive(activeButton, false);
            SetListActive(inactiveButton, true);
            //  ボタンを選択状態に
            if (inactiveButton != null) EventSystem.current.SetSelectedGameObject(inactiveButton[0]);
        }
        else
        {
            SetListActive(activeButton, true);
            SetListActive(inactiveButton, false);
            //  ボタンを選択状態に
            if (activeButton != null) EventSystem.current.SetSelectedGameObject(activeButton[0]);
        }
    }
    //  ボタン類の表示状態を管理　押せないようにとカーソルが移動しないように
    private void SetListActive(List<GameObject> list, bool isActive)
    {
        for (int i = 0;i < list.Count;i++)
        {
            if (list[i] != null)
            {
                list[i].SetActive(isActive);
            }
        }
    }
}
