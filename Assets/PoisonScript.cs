using UnityEngine;
using System.Collections;

public class PoisonScript : MonoBehaviour
{
    public LogicScript logic;
    public GameObject poison;
    public float speed = 0.3f;
    public float bounceHeight = 0.3f;
    private Vector3 startPosition;
    [SerializeField] private Animator poisonAnimator;
    public PlayerMovement rat;

    public AudioSource audioDrinking;

    public AudioSource audioDying;
    public GameObject lostScreen;
    private bool isDrunk = false;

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
        if (isDrunk) return;

        if (collision.gameObject.layer == 3)
        {   
            isDrunk = true;
            GetComponent<Collider2D>().enabled = false;

            poisonAnimator.SetTrigger("IsDrunk");
            rat.IsDying();
            rat.ratIsAlive = false;
            audioDrinking.Play();
            audioDying.Play();
            StartCoroutine(ShowLostScreenAfterDelay(0.5f));
        }
    }

    private IEnumerator ShowLostScreenAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        lostScreen.SetActive(true);
    }

}
