using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public float pickupRange = 0.5f;

    void Update()
    {

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;


        float distance = Vector2.Distance(transform.position, player.transform.position);

        if (distance <= pickupRange)
        {
            Debug.Log("PowerUp Collected!");


            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.IncreaseRocketCount();
            }

            Destroy(gameObject);
        }
    }
}
