using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject snowman;
    public GameObject gift;
    public GameObject iceBlock;
    public GameObject powerUp;
    public GameObject parentOfTargets;
    public GameObject winSprite;
    public Text scoreText;
    public GameObject randomTarget;
    public Text timerText;
    public float timeLeft = 60f;
    public bool gameRunning = true;
    private int score = 0;
    public Text scorefinished;
    public GameObject PowerBackgournd;
    public GameObject PowerupIcon;
    public Text powerupText;
    public AudioSource hitAudio;
    public bool doublePoints = false;
    public float powerUpDuration = 5f;
    public float powerUpTimeLeft = 0f;

    //the text that is written in the Inspector, the seconds are added behind it
    private string powerupLabel;


    private void Start()
    {
        InvokeRepeating("Spawn",1f,1f);
        powerupLabel = powerupText.text;
    }

    private void Update()
    {
        //countdown: only while the round is running
        if (gameRunning)
        {
            timeLeft -= Time.deltaTime;

            //power-up timer: after powerUpDuration seconds the normal points are back
            if (doublePoints)
            {
                powerUpTimeLeft -= Time.deltaTime;
                if (powerUpTimeLeft <= 0)
                {
                    doublePoints = false;
                    powerUpTimeLeft = 0;
                }
            }

            //round up: (int) would already show 0 during the last second while targets still count
            timerText.text = "Zeit: " + Mathf.CeilToInt(timeLeft);

            //power-up display: only visible while doublePoints is on, shows the remaining seconds
            PowerBackgournd.SetActive(doublePoints);
            PowerupIcon.SetActive(doublePoints);
            powerupText.gameObject.SetActive(doublePoints);
            powerupText.text = powerupLabel + Mathf.CeilToInt(powerUpTimeLeft);

            if (timeLeft <= 0)
            {
                EndGame();
            }
        }

        //after the round: press R to start a new round (reloading the scene resets time and score)
        if (!gameRunning && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    //Spawn a target at a random position within a specified x and y range.
    //Instantiate (make a concrete GameObject, i.e., a clone from the given prefeb target) the target as a child
    //of the GameObject ParentTargets. In this case transform.localPosition instead of transform.position is important!!
    private void Spawn()
    {
        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f,202f);

        Vector2 random2DPosition = new Vector2(randomX, randomY);

        //choose the target type with a random number from 0 to 99
        //  0 - 59 -> Snowman  (60 %)
        // 60 - 89 -> IceBlock (30 %)
        // 90 - 99 -> Gift     (10 %)
        int chance = Random.Range(0, 100);
        

        if (chance < 60)
        {
            randomTarget = snowman;
        }
        else if (chance < 90)
        {
            randomTarget = iceBlock;
        }
        else
        {
            randomTarget = gift;
        }

        //rare power-up: extra 5 % chance, replaces the chosen target
        if (Random.Range(0, 100) < 5)
        {
            randomTarget = powerUp;
        }

        GameObject newTarget = Instantiate(randomTarget, parentOfTargets.transform);
        newTarget.transform.localPosition = random2DPosition;
    }

    //is called in the class Target, points can also be negative
    //the old win condition (10 hits / winScore) was replaced by the 60 second time limit
    public void AddScore(int points)
    {
        //after the end of the round no more points are counted
        if (!gameRunning)
        {
            return;
        }

        //power-up active: double the points (negative points are doubled too)
        if (doublePoints)
        {
            points = points * 2;
        }

        score += points;
        print(score);

        scoreText.text = score.ToString();

        hitAudio.Play();
        hitAudio.time = 0.25f; //skip the silence at the beginning of the sound
    }

    //is called in the class Target when the power-up is hit
    public void StartPowerUp()
    {
        if (!gameRunning)
        {
            return;
        }

        //start the effect (another power-up starts the 5 seconds again)
        doublePoints = true;
        powerUpTimeLeft = powerUpDuration;

        hitAudio.Play();
        hitAudio.time = 0.25f;
    }

    //is called when the time is over
    private void EndGame()
    {
        gameRunning = false;
        timeLeft = 0;
        doublePoints = false;
        powerUpTimeLeft = 0;
        PowerBackgournd.SetActive(false);
        PowerupIcon.SetActive(false);
        powerupText.gameObject.SetActive(false);
        CancelInvoke("Spawn");

        //remove all targets 
        foreach (Transform child in parentOfTargets.transform)
        {
            Destroy(child.gameObject);
        }
        winSprite.SetActive(true);
        scorefinished.text = "Dein Score ist: " + score;
        
    }
}
