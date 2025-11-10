using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class iFStatement : MonoBehaviour
{
    float coffeeTempurature = 85.0f;
    float hotLimitTempurature = 70.0f;
    float coldLimitTempurature = 40.0f;
    // Start is called before the first frame update
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) 
            TempuratureTest();

        coffeeTempurature -= Time.deltaTime * 5f;
    }
         
         void TempuratureTest ()



}
