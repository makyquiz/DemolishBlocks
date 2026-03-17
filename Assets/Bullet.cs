using UnityEngine;

public class Bullet : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        Block block = collision.gameObject.GetComponent<Block>();
        
        if (block != null)
        {
            block.BreakJoints();
        }
    }
}
