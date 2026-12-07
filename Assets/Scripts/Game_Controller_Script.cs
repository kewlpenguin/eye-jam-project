using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Game_Controller_Script : MonoBehaviour
{

    public int Soul_count;

    public TextMeshProUGUI Soul_Count_Text;
    public GameObject Spawn_Point_1;
    public GameObject Spawn_Point_2;
    public GameObject Spawn_Point_3;
    public GameObject Spawn_Point_4;
    public GameObject Payment_Display_1;
    public GameObject GG_Fucking_EZ;

    public float Speed_Mult = 1;


    public Vector2 Spawn_Pos;


    public GameObject Enemy_1;
    public GameObject Enemy_2;
    public GameObject Enemy_3;


    public GameObject Soul_Furnace;

    private GameObject Eye_Prefab;

    public bool End_Started;


    public AudioClip Start_Game;
    public AudioSource Main_Audio_Source;


    void Start()
    {
        Spawn_Pos = Spawn_Point_1.transform.position;
        Soul_count = 5;
        StartCoroutine(Spawn_Coroutine());
        End_Started = false;
        Main_Audio_Source = GameObject.Find("Audio Source").GetComponent<AudioSource>();
        Main_Audio_Source.clip = Start_Game;
        Main_Audio_Source.Play();

    }



    void Update()
    {
        if (Spawn_Point_4.gameObject.activeInHierarchy && End_Started == false)
        {
            End_Started = true;
            StartCoroutine(Spawn_Super_Coroutine());
        }
        if (!Payment_Display_1.activeInHierarchy && Soul_count > 9)
        {
            Payment_Display_1.SetActive(true);
        }

        Soul_Count_Text.text = Soul_count.ToString();
        if(Soul_count < 0)
        {
            GG_Fucking_EZ.SetActive(true);
            Main_Audio_Source = GameObject.Find("Audio Source").GetComponent<AudioSource>();
            Main_Audio_Source.clip = Start_Game;
            Main_Audio_Source.Play();
        }

    }


    private IEnumerator Spawn_Coroutine()
    {
        yield return new WaitForSeconds(10);
        Instantiate(Enemy_1, Spawn_Pos  , gameObject.transform.rotation);
        yield return new WaitForSeconds(5);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(7);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(7);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(8);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(6);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(8);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(3);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(3);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(3);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(10);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(1);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(1);
         Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(1f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(1f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(1f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(10f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.2f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(8);
        Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(15);
        Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(1f);
        Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(15);
        Difficulty_Bump();
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.4f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.4f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.4f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.4f);
        Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.4f);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.4f);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.4f);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(2f);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(2f);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(4f);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(10f);
        Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(2f);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(.5f);
        Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
        yield return new WaitForSeconds(5);

        for(int i = 0; i < 9999; i++)
        {
            Difficulty_Bump();
            yield return new WaitForSeconds(10);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.5f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.5f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.5f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.5f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.5f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.5f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.5f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.5f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.5f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(2);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(2);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(2);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(5f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(10);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_1, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(3f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(3f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(3f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(3f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(3f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(3f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(20);
            Difficulty_Bump();
        }


    }

    private void Difficulty_Bump()
    {
        Speed_Mult += .2f;

    }


        private IEnumerator Spawn_Super_Coroutine()
    {
        for (int i = 0; i < 9999; i++)
        {
            yield return new WaitForSeconds(1);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(1);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(4f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_3, Spawn_Pos, gameObject.transform.rotation);
            yield return new WaitForSeconds(.2f);
            Instantiate(Enemy_2, Spawn_Pos, gameObject.transform.rotation);

        }

    }









    }
