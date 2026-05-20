using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

    private float horizontalInput, verticalInput;
    private float speed = 5f;
    private Rigidbody2D rb;

    public LevelManager levelManager;
    private SoundManager soundManager;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        soundManager = FindObjectOfType<SoundManager>();
        if(soundManager == null)
        {
            Debug.LogError("Sound Manager not found in the scene.");
        }
    }

    // Update is called once per frame
    private void Update()
    {
        GetInput();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void GetInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        Debug.Log($"Horizontal: {horizontalInput}, Vertical: {verticalInput}");
    }

    private void MovePlayer()
    {
        // this code is used to handle interactions automatically on basis of physics in 2d games
        Vector2 newVelocity = new Vector2(horizontalInput, verticalInput).normalized * speed;
        rb.velocity = newVelocity;

        // the below code is used if you want to manually handle all the interactions of game objects
        //Vector3 moveDirection = new Vector3(horizontalInput, verticalInput, 0);
        //Vector3 moveDelta = moveDirection.normalized * speed * Time.deltaTime;
        //transform.position += moveDelta;
    }

    private void PlayerDied()
    {
        soundManager.PlayGameOverAudio();
        levelManager.OnPlayerDeath();
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log(gameObject.name + " got collided with: " + other.gameObject.name);

        if(other.gameObject.CompareTag("Obstacle"))
        {
            PlayerDied();
        }
    }

    private void LevelComplete()
    {
        soundManager.PlayLevelCompleteAudio();
        levelManager.OnLevelComplete();
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Finish"))
        {
            LevelComplete();
        }
    }

}
