using UnityEngine;

public class PlayerCollisions : MonoBehaviour
{
   
    private PlayerHealth playerHealth;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!hit.gameObject.CompareTag("Mortal")) return;
        
        Debug.Log(hit.gameObject.name);
      
        if(playerHealth != null) playerHealth.Kill(hit.gameObject);
    }
    
}
