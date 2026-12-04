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
    public Text powerupText;
    public AudioSource hitAudio;
    public bool doublePoints = false;
    public float powerUpDuration = 5f;
    public float powerUpTimeLeft = 0f;

    //combo: counts the good hits in a row, from comboStart hits on every hit gets comboBonus extra points
    public Text comboText;
    public int combo = 0;
    public int comboStart = 3;
    public int comboBonus = 5;

    //is set to true when a target was hit in this frame (needed for the miss detection)
    private bool hitThisFrame = false;

    //difficulty: new targets get faster the longer the round runs
    public float startSpeed = 150f;    //speed at the beginning (lower limit)
    public float speedIncrease = 4f;   //extra speed per played second
    public float maxSpeed = 350f;      //upper limit, so it stays playable
    public float currentSpeed = 150f;  //speed for the next target, visible in the Inspector
    private float roundLength;         //length of the round, remembered at the start

    //combo pop effect: on every hit the combo text jumps bigger and flashes, then goes back to normal
    public float comboPopSize = 1.4f;
    public Color comboBonusColor = new Color(1f, 0.5f, 0.1f);  //orange as long as there is a bonus
    private Color comboNormalColor;                             //the color from the Inspector (yellow)

    //combo zoom: from comboStart on the backgrounds get a bit bigger (as if you get closer)
    public Transform background;
    public float comboZoom = 1.08f;    //size of the backgrounds while there is a combo bonus


    private void Start()
    {
        InvokeRepeating("Spawn",1f,1f);
        comboNormalColor = comboText.color;

        //2x text is always active, but has size 0 until a power-up is hit
        powerupText.gameObject.SetActive(true);
        powerupText.transform.localScale = Vector3.zero;
        ShowCombo();
        roundLength = timeLeft;
    }

    private void Update()
    {
        //combo pop effect: every frame the text shrinks a bit back to size 1 and the color fades back
        comboText.transform.localScale = Vector3.Lerp(comboText.transform.localScale, Vector3.one, 8f * Time.deltaTime);
        Color targetColor = comboNormalColor;
        if (combo >= comboStart)
        {
            targetColor = comboBonusColor;
        }
        comboText.color = Color.Lerp(comboText.color, targetColor, 6f * Time.deltaTime);

        //combo zoom: size 1 without bonus, comboZoom from comboStart on (normal and power-up background)
        float zoom = 1f;
        if (combo >= comboStart)
        {
            zoom = comboZoom;
        }
        //Lerp: slowly zoom in and out instead of jumping
        Vector3 zoomScale = new Vector3(zoom, zoom, 1f);
        background.localScale = Vector3.Lerp(background.localScale, zoomScale, 3f * Time.deltaTime);
        PowerBackgournd.transform.localScale = Vector3.Lerp(PowerBackgournd.transform.localScale, zoomScale, 3f * Time.deltaTime);

        //countdown: only while the round is running
        if (gameRunning)
        {
            timeLeft -= Time.deltaTime;

            //difficulty: speed grows with the played time, Mathf.Clamp keeps it between startSpeed and maxSpeed
            float playedTime = roundLength - timeLeft;
            currentSpeed = Mathf.Clamp(startSpeed + playedTime * speedIncrease, startSpeed, maxSpeed);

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

            //power-up display: background only while doublePoints is on
            PowerBackgournd.SetActive(doublePoints);

            //2x text: target size 1 while the power-up runs, 0 when it is over -> at the end it shrinks away
            //(the start animation is in StartPowerUp)
            float powerupSize = 0f;
            if (doublePoints)
            {
                powerupSize = 1f;
                powerupText.text = "2x  " + Mathf.CeilToInt(powerUpTimeLeft);
            }
            powerupText.transform.localScale = Vector3.Lerp(powerupText.transform.localScale, new Vector3(powerupSize, powerupSize, 1f), 10f * Time.deltaTime);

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

    //LateUpdate runs after all OnMouseDown and Update calls of this frame
    private void LateUpdate()
    {
        //miss detection: there was a left click, but no target was hit -> combo is lost
        if (gameRunning && Input.GetMouseButtonDown(0) && !hitThisFrame)
        {
            //only flash red if there was a combo to lose
            if (combo > 0)
            {
                combo = 0;
                PopCombo(Color.red);
            }
            ShowCombo();
        }
        hitThisFrame = false;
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

        hitThisFrame = true;

        //combo: a good target (positive points) counts up, a bad target (ice block) resets the combo
        if (points > 0)
        {
            combo++;
            if (combo >= comboStart)
            {
                points = points + comboBonus;
            }
            PopCombo(Color.white);
        }
        else
        {
            if (combo > 0)
            {
                PopCombo(Color.red);
            }
            combo = 0;
        }
        ShowCombo();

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

    //makes the combo text jump bigger and gives it a flash color, Update() then brings it back to normal
    private void PopCombo(Color flashColor)
    {
        //the higher the combo, the bigger the jump, but never more than double size
        float size = Mathf.Min(comboPopSize + combo * 0.1f, 2f);
        comboText.transform.localScale = new Vector3(size, size, 1f);
        comboText.color = flashColor;
    }

    //shows the combo, and the bonus as soon as there is one
    private void ShowCombo()
    {
        if (combo >= comboStart)
        {
            comboText.text = "Combo x" + combo + "  +" + comboBonus;
        }
        else
        {
            comboText.text = "Combo x" + combo;
        }
    }

    //is called in the class Target when the power-up is hit
    public void StartPowerUp()
    {
        if (!gameRunning)
        {
            return;
        }

        hitThisFrame = true;

        //start the effect (another power-up starts the 5 seconds again)
        doublePoints = true;
        powerUpTimeLeft = powerUpDuration;

        //start animation: the 2x text starts very big and "slams" down to size 1 (Update shrinks it)
        powerupText.text = "2x  " + Mathf.CeilToInt(powerUpTimeLeft);
        powerupText.transform.localScale = new Vector3(2.5f, 2.5f, 1f);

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
        powerupText.gameObject.SetActive(false);
        CancelInvoke("Spawn");

        //remove all targets 
        foreach (Transform child in parentOfTargets.transform)
        {
            Destroy(child.gameObject);
        }
        winSprite.SetActive(true);

        //highscore: compare with the saved one and save the new score only if it is better
        bool newHighscore = SaveHighscore();
        int highscore = PlayerPrefs.GetInt("Highscore");

        scorefinished.text = "Dein Score ist: " + score;
        if (newHighscore)
        {
            scorefinished.text += "\n<size=30>NEUER HIGHSCORE!</size>";
        }
        else
        {
            scorefinished.text += "\n<size=30>Highscore: " + highscore + "</size>";
        }
    }

    //saves the score as highscore if it is better than the old one (PlayerPrefs stay after closing the game)
    //returns true if there is a new highscore
    private bool SaveHighscore()
    {
        //first round ever: there is no highscore yet, so this score is the highscore (also if it is negative)
        if (!PlayerPrefs.HasKey("Highscore") || score > PlayerPrefs.GetInt("Highscore"))
        {
            PlayerPrefs.SetInt("Highscore", score);
            PlayerPrefs.Save();
            return true;
        }

        //worse or same score: the old highscore stays
        return false;
    }
}
