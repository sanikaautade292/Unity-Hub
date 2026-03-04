using UnityEngine; public class Balloon : MonoBehaviour{     public float bounceForce = 2f;  // adjust for stronger or weaker bounce 
    void Start(){ 
        Rigidbody rb = GetComponent<Rigidbody>(); 
        if (rb != null) { 
            // Add an initial upward bounce             rb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse); 
        }} 
    void OnMouseDown() { 
        // Pop/disappear when clicked 
        Destroy(gameObject); 
    }} 
