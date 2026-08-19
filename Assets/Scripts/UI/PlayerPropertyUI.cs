using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.FullSerializer;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UI;

public class PlayerPropertyUI : MonoBehaviour
{
    public static PlayerPropertyUI Instance {  get; private set; }

    private GameObject uiGameObject;

    private Image hpProgressBar;
    private TextMeshProUGUI hpText;

    private Image levelProgressBar;
    private TextMeshProUGUI levelText;

    private GameObject propertyGrid;
    private GameObject propertyTemplate;
    private Image weaponIcan;

    private PlayerProperty pp;
    private PlayerAttack pa;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {

        uiGameObject = transform.Find("UI").gameObject;
        hpProgressBar = transform.Find("UI/HPProgressBar/ProgressBar").GetComponent<Image>();
        hpText = transform.Find("UI/HPProgressBar/HPText").GetComponent<TextMeshProUGUI>();
        levelProgressBar = transform.Find("UI/LevelProgressBar/ProgressBar").GetComponent<Image>();
        levelText = transform.Find("UI/LevelProgressBar/LevelText").GetComponent<TextMeshProUGUI>();

        propertyGrid = transform.Find("UI/ProperyGrid").gameObject;
        propertyTemplate = transform.Find("UI/ProperyGrid/PropertyTemplate").gameObject;
        weaponIcan = transform.Find("UI/weaponIcon").GetComponent<Image>();

        propertyTemplate.SetActive(false);

        GameObject player = GameObject.FindGameObjectWithTag(Tag.PLAYER);
        pp = player.GetComponent<PlayerProperty>();
        pa = player.GetComponent<PlayerAttack>();
        UpdatePlayerPropertyUI();
        Hide(); 
            }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            if (uiGameObject.activeSelf)
            {
                Hide();//隐藏
            }
            else
            {
                Show();
            }
        }
    }

    public void UpdatePlayerPropertyUI()
    {


        hpProgressBar.fillAmount = pp.hpValue / (float)pp.maxHpValue;
        hpText.text = pp.hpValue + "/"+ pp.maxHpValue;

        levelProgressBar.fillAmount = pp.currentExe * 1.0f / (pp.level*30);
        levelText.text = pp.level.ToString();

       ClearGrid();

        Addproperty("饥饿值：" + pp.energyValue);
        Addproperty("精神值：" + pp.mentalValue);

        foreach (var item in pp.propertyDict)
        {
            string propertyName = "";
            switch (item.Key)
            {
                case PropertyType.HpValue:
                    propertyName = "生命值";
                    break;
                case PropertyType.EnergyValue:
                    propertyName = "饥饿值";
                    break;
                case PropertyType.MentalValue:
                    propertyName = "精神值";
                    break;
                case PropertyType.SpeedValue:
                    propertyName = "速度：";
                    break;
                case PropertyType.AttacckValue:
                    propertyName = "攻击：";
                    break;
                default:
                    break;
            }
            int sum = 0;//求和
            foreach (var item1 in item.Value)
            {
                sum += item1.value;
            }
            Addproperty(propertyName + sum);
        }
        if (pa.WeaponIcon != null)//更新武器
        {
            weaponIcan.sprite = pa.WeaponIcon;
        }
    }

    public void ClearGrid()
    {
        foreach (Transform child in propertyGrid.transform)
        {
            if (child.gameObject.activeSelf)
            {
                Destroy(child.gameObject);
            }
        }
    }
    public void Addproperty (string propertyStr)
    {
        GameObject go = GameObject.Instantiate(propertyTemplate);
        go.SetActive(true);
        go.transform.parent = propertyGrid.transform;
        go.transform.Find("Property").GetComponent<TextMeshProUGUI>().text = propertyStr;
    }
    private void Show()
    {
        uiGameObject.SetActive(true);
    }
    private void Hide()
    {
        uiGameObject.SetActive(false);
    }
}
