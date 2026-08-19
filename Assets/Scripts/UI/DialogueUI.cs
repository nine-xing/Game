using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }//get 读取 set 赋值

    private TextMeshProUGUI NameText;
    private TextMeshProUGUI ContentText;//TextMeshProUGUI文本组件
    private Button ContinueButton;//按钮组件

    public List<string> contentList;
    private int conentIndex = 0;

    public GameObject uiGameObject;
    private void Awake()
    {
        if (Instance != null && Instance != this)//确保DialogueUI（对话框）唯一性 防止出现2个DialogueUI时调用出错
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    public void Start()
    {   //Find()按路径查找子物体
        NameText = transform.Find("UI/NameTextBg/NameText").GetComponent<TextMeshProUGUI>();//名字
        ContentText = transform.Find("UI/ContentText").GetComponent<TextMeshProUGUI>();//对话框
        ContinueButton = transform.Find("UI/ContinueButton").GetComponent<Button>();
        ContinueButton.onClick.AddListener(this.OnContinueButtonClick);//onClick点击动作 AddListener()添加监听事件如果发生就调用OnContinueButtonClick
        uiGameObject = transform.Find("UI").gameObject;
        Hide();


    }

    public void Show()
    {
        uiGameObject.SetActive(true);//SetActive() 控制物体的激活状态  gameObject 当前脚本所挂载的物体
    }
    public void Show(string name, string[] content)//方法重载
    {
        NameText.text = name;
        contentList = new List<string>();//实例化一个新的字符串集合
        contentList.AddRange(content);
        conentIndex = 0;
        // ContentText.text = contentList[0];
        uiGameObject.SetActive(true);
        OnContinueButtonClick();

    }
    public void Hide() //隐藏
    {
        uiGameObject.SetActive(false);
    }        

    private void OnContinueButtonClick()
    {

        
        if (conentIndex >= contentList.Count)//contentList.Count 集合长度
        {
            Hide();
            return;
        }
        ContentText.text = contentList[conentIndex];
        conentIndex++;
        
        
    }
}
