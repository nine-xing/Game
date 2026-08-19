using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class InventoryUI : MonoBehaviour
{
    //控制背包显示隐藏
    
    public static InventoryUI Instance { get; private set; }
    private GameObject uiGameObject;
    private GameObject content;
    public GameObject itemPrefab;

    private bool isShow = false;

    public ItemDetailUI itemDetailUI;
    private void Awake()
    {
        if ( Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
    }
    void Start()
    {
        uiGameObject = transform.Find("UI").gameObject;
        content = transform.Find("UI/ListBg/Scroll View/Viewport/Content").gameObject;
        Hide();

    }

    public void Update()
    {
        if(Input.GetKeyDown(KeyCode.B))
        {
            if (isShow)
            {
                Hide();
                isShow = false;
            }
            else
            {
                Show();
                isShow = true;
            }
        }
    }

    public void Show()
    {
        uiGameObject.SetActive(true);
    }
    public void Hide()
    {
        uiGameObject.SetActive(false);
    }
   public void AddItem(ItemSO itemSO)//存放物品
    {
        GameObject itemGo = GameObject.Instantiate(itemPrefab); //创建Item
        itemGo.transform.parent = content.transform;    //Item放在conten子集
        ItemUI itemUI = itemGo.GetComponent<ItemUI>();  //创建Item的脚本 并赋值Item脚本
        
        itemUI.InitItem(itemSO);
    }
    public void OnItemClick(ItemSO itemSO,ItemUI itemUI)
    {
        itemDetailUI.UpdateItemDetmDetailUI(itemSO,itemUI);
    }
    public void OnItemUse(ItemSO itemSO,ItemUI itemUI)
    {
        Destroy(itemUI.gameObject);
        InventoryManager.Instance.RemovItem(itemSO);

        GameObject.FindGameObjectWithTag(Tag.PLAYER).GetComponent<player>().UseItem(itemSO);
    }
    
}
