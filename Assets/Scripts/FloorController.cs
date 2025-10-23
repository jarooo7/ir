using UnityEngine;

public class FloorController : MonoBehaviour
{

    public GameObject floorTile1, floorTile2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        floorTile1.transform.position -= new Vector3(GameManager.instance.worldScrollingSpeed, 0, 0);
        floorTile2.transform.position -= new Vector3(GameManager.instance.worldScrollingSpeed, 0, 0);


        if (floorTile2.transform.position.x < 0)
        {
            floorTile1.transform.position += new Vector3(32, 0, 0);

            var tmp = floorTile1;
            floorTile1 = floorTile2;
            floorTile2 = tmp;
        }
    }
}
