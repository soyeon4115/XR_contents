using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class active_hand_objects : MonoBehaviour {

    public GameObject[] obejcts;
    public float Delay_time;

	
	void OnTriggerEnter(Collider col) {
        if (col.tag == "Left" || col.tag == "Right")
        {
            StartCoroutine(Wait());
          

        }
	}

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(Delay_time);
        foreach (GameObject obj in obejcts)
        {
            obj.SetActive(true);
        }
    }
}
