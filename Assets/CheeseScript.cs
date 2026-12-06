using UnityEngine;
using System.Collections;

public class CheeseScript : MonoBehaviour
{
    public LogicScript logic;
    public GameObject cheese;
    public float speed = 0.3f;
    public float bounceHeight = 0.3f;
    private Vector3 startPosition;
    [SerializeField] private Animator cheeseAnimator;
    public PlayerMovement rat;

    public AudioSource audioEating;
    private bool isCollected = false;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

        if (logic != null && logic.rat != null)
        {
            rat = logic.rat;
        }

        // Store the starting position of the cheese
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // Make the cheese bounce up and down
        float yOffset = Mathf.PingPong(Time.time * speed, bounceHeight);
        transform.position = startPosition + new Vector3(0, yOffset, 0);
    }

    // Detect collision with the player
    private void OnTriggerEnter2D(Collider2D collision)
    {   
        if (isCollected) return;

        if (collision.gameObject.layer == 3)
        {   
            isCollected = true;
            GetComponent<Collider2D>().enabled = false;

            cheeseAnimator.SetTrigger("IsEaten");
            logic.addScore(1);
            rat.ratIsAlive = false;
            audioEating.time = 0.7f;
            audioEating.Play();
            StartCoroutine(DestroyAfterDelay(0.35f));
        }
    }

    private IEnumerator DestroyAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(this.gameObject);
        if (logic.playerScore < 3) {
            rat.ratIsAlive = true;
        }
        
    }
}
