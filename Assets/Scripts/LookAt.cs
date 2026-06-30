using UnityEngine;

public class LookAt : MonoBehaviour
{
    static public GameObject target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (target == null)
        {
            target = this.gameObject;
            Debug.Log("Target is null, setting to this game object. Defaulting to parent GameObject.");
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(target){
            transform.LookAt(target.transform);
        }
    }
}
