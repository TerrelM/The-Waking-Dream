using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Transform player;
    public Vector3 offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 playerPosition = player.position;
        transform.position = playerPosition + offset;
    }
}
