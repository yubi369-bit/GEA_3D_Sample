using UnityEngine;

public class ClassPractice : MonoBehaviour
{
    [ContextMenu("클래스 실습")]
    void ShowWeapon()
    {
        Weapon sword = new Weapon("낡은 검",2);
        
        for(int i = 0; i < 3; i++)
        {
            if(sword.Use())
            {
                Debug.Log(sword.name + " 남은 내구도 " + sword.durability);
            }
            else
            {
                Debug.Log(sword.name + " 파괴됨");
            }
        }
    }
}
