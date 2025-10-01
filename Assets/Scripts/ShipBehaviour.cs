/* Unity Game Programming
 * Deep Space 2 Project
 * Deep Space 2 Author
 * Project Date
 */

using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class ShipBehaviour : MonoBehaviour 
{
	// adjust this value to change the ship speed
	private float speed = 2.0F;

	// this will hold the score text
	public TextMeshProUGUI scoreText;

	// this will hold the game over message
	public TextMeshProUGUI messageText;

	// keep track of how many asteroids were hit
	private int score = 0;

	// private variable to show when the game is over
	private bool gameOver;

	// The ship will use this Teleporter object
	private Teleporter porter;

	// reference to laser prefab
	public GameObject laserPrefab;

	// reference to laser prefab
	public GameObject asteroidPrefab;

	// Use this for initialization
	void Start () 
	{
		// create a new Teleporter object
		porter = new Teleporter (Camera.main);

		// reset score text
		score = 0;
		scoreText.text = "0";

		// create three starting asteroids
		createAsteroid ();
		createAsteroid ();
		createAsteroid ();

		InvokeRepeating("createAsteroid",1f,3f);
		Debug.Log("Invoke repeating");
		// STUDENT CODE GOES HERE
		// schedule more asteroids to be created, repeating 

	}
	
	// Update is called once per frame
	void Update () 
	{
		// if the game is not over
		if (!gameOver) 
		{
			// move the space ship in the +X direction 
			// (rotation will adjust direction)
			transform.Translate(speed * Time.deltaTime, 0, 0);

			// Get steering left/right input.  Adjust the 200.0F scale factor
			// to turn faster or slower
			Vector2 moveValue = InputSystem.actions.FindAction("Move").ReadValue<Vector2>();
			float rotation = moveValue.x * Time.deltaTime * 200.0F;

			// rotate left or right according to current input
			// (rotation will be 0 if no input)
			transform.Rotate(0, 0, -rotation);

			// wrap it around to the other side, if needed
			porter.Wrap(gameObject);

            // if the "Jump" key (space bar) has just been pressed this frame
            bool clicked = InputSystem.actions.FindAction("Jump").WasPressedThisFrame();
            if (clicked)
            {
                // fire a new laser shot
                fireShot();
			}
		}
	}

	void OnTriggerEnter2D(Collider2D otherObject)
	{
		// get the tag on the other object
		string otherTag = otherObject.gameObject.tag;

		// if it is an asteroid
		if (otherTag.Equals("asteroid")) 
		{
			// game is over
			gameOver = true;
			messageText.text = "Game Over";
		}
	}

	// public to allow other scripts to update the score
	public void IncreaseScore()
	{
		score++;
		scoreText.text = score.ToString();
	}

	// called to create a new asteroid in a random location
	void createAsteroid()
	{
		// only create new asteroids while the game is in-progress
		if (!gameOver) 
		{
			// calculate starting X and Y coordinates
			// somewhere at the top edge of the main camera area
			float worldHeight = Camera.main.orthographicSize * 2.0F;
			float worldWidth = worldHeight * Camera.main.aspect;

			// we are using top edge as a starting point so asteroid
			// is less likely to appear directly on top of the ship!
			Vector2 position;
			position.x = Random.value * worldWidth - worldWidth / 2.0F; 
			position.y = worldHeight / 2.0F;  // top edge

			// STUDENT CODE GOES HERE
			Instantiate(asteroidPrefab,position,Quaternion.identity);
			
			// create new asteroid at the calculated position, with no rotation.
		}
	}
	IEnumerator scheduleDestroy(float delay,GameObject target)
	{
		yield return new WaitForSeconds(delay);
		Destroy(target);
	}
	// launch a new laser shot at the current ship's location and direction.
	void fireShot()
	{
		GameObject shot = Instantiate(laserPrefab,transform.position,transform.rotation);
		StartCoroutine( scheduleDestroy(1f, shot) ); // schedule the shot to be destroyed 1.0 seconds later
		
	}

	// STUDENT CODE GOES HERE
	// this function destroys the target object after the specified delay

}
