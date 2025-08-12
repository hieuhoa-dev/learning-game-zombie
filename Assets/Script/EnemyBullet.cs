using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] Vector3 movementDirection;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject,5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (movementDirection == Vector3.zero) return;
        transform.position += movementDirection*Time.deltaTime; 

    }
    public void SetMovementDirection(Vector3 disrection)
    {
        movementDirection = disrection;
    }
}
