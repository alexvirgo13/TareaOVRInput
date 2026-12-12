using System.Collections;
using Oculus.Haptics;
using UnityEngine;
using static OVRInput;

public class ShootBullet : MonoBehaviour
{
    public float latency = 0.5f;
    public float shootForce;

    private float lastShoot;

    public GameObject Bullet;
    public GameController gameController;
    public Transform shootPoint;
    public HapticClip hapticClip;
    public AudioSource audioSource; 

    private HapticClipPlayer hapticClipPlayer;
    
    void Awake()
    {
        hapticClipPlayer = new HapticClipPlayer(hapticClip);
    }

    void Update()
    {
        if (Time.time < (lastShoot + latency))
        {
            return;
        }

        if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
        {
            GameObject bulletInstance = Instantiate(Bullet, shootPoint.position, shootPoint.rotation);
            bulletInstance.GetComponent<BulletManager>().gameController = gameController;
            bulletInstance.GetComponent<Rigidbody>().AddForce(shootPoint.forward * shootForce);

            //hapticClipPlayer.Play(Oculus.Haptics.Controller.Right);
            StartCoroutine(VibrateForSeconds(0.1f, 1f, 1f, OVRInput.Controller.RTouch));

            if (audioSource != null) audioSource.Play();
            
            lastShoot = Time.time;
        }

    }

    IEnumerator VibrateForSeconds(float duration, float frequency, float amplitude, OVRInput.Controller controller)
    {
        OVRInput.SetControllerVibration(frequency, amplitude, controller);
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0, 0, controller);
    }
}
