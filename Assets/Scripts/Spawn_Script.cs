using UnityEngine;

public class Spawn_Script : MonoBehaviour
{
    public GameObject Box_Cover_1;
    public GameObject Box_Cover_2;
    public GameObject Box_Cover_3;
    public GameObject Bible_Ending;
    public GameObject You_Win_Screen;

    public GameObject Spawner_1;
    public GameObject Spawner_2;
    public GameObject Spawner_3;
    public GameObject Spawner_4;

    public AudioClip Win_Sound;
    public AudioClip Reveal_New_Area_Sound;
    public AudioSource Main_Audio_Source;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        if (GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count > 10)
        {
            gameObject.GetComponent<SpriteRenderer>().enabled = true;
        }
    }

    private void OnMouseDown()
    {
        if (GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count > 10 && Box_Cover_1.gameObject.activeInHierarchy && Box_Cover_1 == gameObject) // if we have 10 souls and cover 1 is active
        {
            GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count -= 10;

            Main_Audio_Source = GameObject.Find("Audio Source").GetComponent<AudioSource>();
            Main_Audio_Source.clip = Reveal_New_Area_Sound;
            Main_Audio_Source.Play();

            Box_Cover_1.gameObject.SetActive(false);
            Spawner_1.SetActive(false);
            Spawner_2.SetActive(true);
            GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Spawn_Pos = Spawner_2.transform.position;
        }

        else if (GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count > 10 && Box_Cover_2.gameObject.activeInHierarchy && Box_Cover_2 == gameObject && Box_Cover_1.gameObject.activeInHierarchy == false)
        {
            GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count -= 10;

            Main_Audio_Source = GameObject.Find("Audio Source").GetComponent<AudioSource>();
            Main_Audio_Source.clip = Reveal_New_Area_Sound;
            Main_Audio_Source.Play();

            Box_Cover_2.gameObject.SetActive(false);
            Spawner_2.SetActive(false);
            Spawner_3.SetActive(true);
            GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Spawn_Pos = Spawner_3.transform.position;
        }

        else if (GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count > 10 && Box_Cover_3.gameObject.activeInHierarchy && (Box_Cover_3 == gameObject) && Box_Cover_2.gameObject.activeInHierarchy == false) // if the object we click is this
        {
            GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count -= 10;

            Main_Audio_Source = GameObject.Find("Audio Source").GetComponent<AudioSource>();
            Main_Audio_Source.clip = Reveal_New_Area_Sound;
            Main_Audio_Source.Play();

            Box_Cover_3.gameObject.SetActive(false);
            Spawner_3.SetActive(false);
            Spawner_4.SetActive(true);
            GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Spawn_Pos = Spawner_4.transform.position;
        }

        else if (GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count > 49 && Bible_Ending.gameObject.activeInHierarchy && (Bible_Ending == gameObject) && Box_Cover_3.gameObject.activeInHierarchy == false) // if the object we click is this
        {
            GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count -= 50;

            Main_Audio_Source = GameObject.Find("Audio Source").GetComponent<AudioSource>();
            Main_Audio_Source.clip = Win_Sound;
            Main_Audio_Source.Play();

            Bible_Ending.gameObject.SetActive(false);
            Spawner_4.SetActive(false);
            You_Win_Screen.SetActive(true);
            GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Spawn_Pos = new Vector2(-999,999); //off screen, Im too lazy and this project took way way too long
        }
    }
}
