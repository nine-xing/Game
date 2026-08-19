using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCOpj : InteractableObject
{
    public string name;
    public string[] contentList;

    //public DialogueUI dialogueUI;
   protected override void Interact()   
    {
        DialogueUI.Instance.Show(name,contentList);
        //单例模式 可以使别的脚本想要调用 Show 方法显示对话时，不需要去找这个物体，直接打出 DialogueUI.Instance.Show(...) 就可以跨脚本调用
        //因为u3d里面调用不同脚本是需要先寻找物体再去找脚本，但是单例模式可以如上所述
    }
}
