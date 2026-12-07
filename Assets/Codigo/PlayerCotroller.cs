using UnityEngine;

public class PlayerCotroller : MonoBehaviour
{
    [SerializeField]  PlayerMovement playerMovement;
    [SerializeField] private AnimatorController animatorController;


    public void Update()
    {
        animatorController.Setint("Velocidad", Mathf.Abs(playerMovement.rigid.linearVelocity.x) > 0.1f ? 1 : 0);
    }
}
