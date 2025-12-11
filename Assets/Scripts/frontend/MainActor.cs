using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class MainActor : MonoBehaviour
{
    [DllImport("libromanian.dylib")]
    private static extern Int32 get_num();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log($"MainActor start, number is {get_num()}");
        
        
        
        ;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
