using UnityEngine;
using System.Collections;
using TMPro;
public class Push : MonoBehaviour
{
    public string Move_Direction;
    public float Move_Speed = 500f;
    public float Health = 99;
    public int Soul_Drops = 0;


    public GameObject Soul_Furnace;
    public AudioClip Death_Sound;
    public AudioClip Damage_Furnace;
    public AudioSource Main_Audio_Source;

    public TextMeshProUGUI Soul_Counter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.transform.Translate(new Vector2(Random.Range(-.5f, .5f), Random.Range(-.5f, .5f)));


        if (gameObject.CompareTag("enemy1"))
        {
            Health = 1;
            Soul_Drops = 1;
            Move_Speed = .5f * GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Speed_Mult;
        }
        else if (gameObject.CompareTag("enemy2"))
        {
            Health = 3;
            Soul_Drops = 1;
            Move_Speed = .3f * GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Speed_Mult;
        }
        else if (gameObject.CompareTag("enemy3"))
        {
            Health = 15;
            Soul_Drops = 1;
            Move_Speed = .2f * GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Speed_Mult;
        }

    }

    // Update is called once per frame
    void Update()
    {
        if(Health <= 0)
        {
            GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count += Soul_Drops;
            Main_Audio_Source = GameObject.Find("Audio Source").GetComponent<AudioSource>();
            Main_Audio_Source.clip = Death_Sound;
            Main_Audio_Source.Play();
            Destroy(gameObject);
        }



    }
 
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("right"))
        {
            Move_Direction = "right";
            Vector2 tmp = new Vector2(1, 0);
            gameObject.transform.Translate(tmp * Move_Speed *  Time.deltaTime);
        }

        if (collision.gameObject.CompareTag("left"))
        {
            Move_Direction = "left";
            Vector2 tmp = new Vector2(-1, 0);
            gameObject.transform.Translate(tmp * Move_Speed * Time.deltaTime);
        }

        if (collision.gameObject.CompareTag("up"))
        {
            Move_Direction = "up";
            Vector2 tmp = new Vector2(0, 1);
            gameObject.transform.Translate(tmp * Move_Speed * Time.deltaTime);
        }

        if (collision.gameObject.CompareTag("down"))
        {
            Move_Direction = "down";
            Vector2 tmp = new Vector2(0, -1);
            gameObject.transform.Translate(tmp * Move_Speed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("furnace")) 
        {
            GameObject.Find("Game Controller").GetComponent<Game_Controller_Script>().Soul_count -= Soul_Drops;
            Main_Audio_Source = GameObject.Find("Audio Source").GetComponent<AudioSource>();
            Main_Audio_Source.clip = Damage_Furnace;
            Main_Audio_Source.Play();
            Destroy(gameObject);
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("shot"))
        {
            Health -= 1;

        }
    }


}
