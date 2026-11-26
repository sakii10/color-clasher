using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinController : MonoBehaviour
{
   private void Update()
    {
        transform.Rotate(0, 3, 0);
        transform.position = Vector3.MoveTowards(
            transform.position,
            transform.position - Vector3.forward,
            Mathf.Round(PlayerController.speed) * Time.deltaTime);
        
        if (transform.position.z <= -49)
            ObjectPools.Instance.ReturnToPool(this);
    }
}