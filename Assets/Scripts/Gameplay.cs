using TMPro;
using UnityEngine;
using UnityEngine.UI;
[System.Serializable]

public class Character
{
    public string name; //attributes
    public int hp;
    public Character(string n, int h) //constructor ทำงานอัติโนมัติเมื่อมีการสร้าง object มีชื่อเดียวกันกับ class ใช้กำหนค่าเริ่มต้น
    {
        name = n;
        hp = h;
    }
}

public class Gameplay : MonoBehaviour
{
    TextMeshProUGUI playerName;
    Image hpBar;
    Character player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = new Character("PicoChan", 50); //สร้าง object player จาก class Character
        playerName = GameObject.Find("PlayerName").GetComponent<TextMeshProUGUI>();
        hpBar = GameObject.Find("HP").GetComponent<Image>();
        playerName.text = player.name; //แสดงชื่อตัวละคร
    }

    // Update is called once per frame
    void Update()
    {
        hpBar.fillAmount -= (float)player.hp / 100; //ลดพลังชีวิต
    }
}
