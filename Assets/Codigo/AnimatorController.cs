using System;
using UnityEngine;

public class AnimatorController : MonoBehaviour

{ 
[SerializeField] Animator animator;
public event Action<string> AnimationEventTriggered;



public void SetTrigger(string name)
{
    animator.SetTrigger(name);
}
public void Setfloat(string name, float value)
{
    animator.SetFloat(name, value);
}
public void SetBool(string name, bool value)
{
    animator.SetBool(name, value);
}
public void Setinteger(string name, int value)
{
    animator.SetInteger(name, value);
}
public void AnimationEvent(string eventname)
{
    AnimationEventTriggered?.Invoke(eventname);
}


}



