using UnityEngine;

public class Target : MonoBehaviour
{
    public GameManager gameManager;

    //points for hitting this target, set in the Inspector of each prefab (can be negative)
    public int points = 10;

    //true only on the PowerUp prefab: starts double points instead of giving points
    public bool isPowerUp = false;

    //makes sure that a target is only counted once
    private bool alreadyHit = false;

    //movement: speed in units per second, direction 1 = right, -1 = left
    public float speed = 150f;
    private float direction = 1f;

    //how long the target stays before it disappears (in seconds)
    public float lifeTime = 3f;

    //particle effect that is shown when the target is hit
    public ParticleSystem shatterPrefab;

    private void Start()
    {
        //create a reference to the GameManager script
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, lifeTime);

        //difficulty: every new target takes the current speed from the GameManager
        speed = gameManager.currentSpeed;
    }

    private void Update()
    {
        //move the target sideways. Time.deltaTime makes the speed independent of the frame rate
        transform.localPosition += new Vector3(speed * direction * Time.deltaTime, 0f, 0f);

        //at the edge of the screen change the direction
        //canvas is 960 wide (edge at 480), minus about 55 for the radius of the ball -> 425
        if (transform.localPosition.x > 425f)
        {
            direction = -1f;
        }
        else if (transform.localPosition.x < -425f)
        {
            direction = 1f;
        }
    }

    private void OnMouseDown()
    {
        //if this target was already hit, do nothing
        if (alreadyHit)
        {
            return;
        }
        alreadyHit = true;

        //power-up starts the effect, every other target gives its points to the GameManager
        if (isPowerUp)
        {
            gameManager.StartPowerUp();
        }
        else
        {
            gameManager.AddScore(points);
        }

        //show the shards at the position of the target (the effect destroys itself)
        ParticleSystem shatter = Instantiate(shatterPrefab, transform.position, Quaternion.identity);

        //the shards use the picture of this target as texture
        ParticleSystemRenderer shardRenderer = shatter.GetComponent<ParticleSystemRenderer>();
        shardRenderer.material.mainTexture = GetComponent<SpriteRenderer>().sprite.texture;

        Destroy(gameObject);
    }
}
