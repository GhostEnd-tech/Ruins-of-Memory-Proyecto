using System;
using UnityEngine;

public class AnimatorController : MonoBehaviour

{ 
[SerializeField] Animator animator;




    public void Setint(string parameterName, int value)
    {
        animator.SetInteger(parameterName, value);
    }
   


}



