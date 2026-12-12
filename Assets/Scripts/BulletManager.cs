using UnityEngine;

public class BulletManager : MonoBehaviour
{
    public GameController gameController;

    void OnCollisionEnter(Collision obj)
    {
        Debug.Log("Derribado");
        //if (gameController != null)
            gameController.TargetHit(obj.gameObject);
        

        //if (GameController.Instance != null)
        //   GameController.Instance.TargetHit(obj.gameObject);
    }


}
