using UnityEngine;

public class toggleGunLight : MonoBehaviour
{
    public Light gunLight;

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.One)) gunLight.enabled = !gunLight.enabled;

        if (gunLight.enabled)
        {
            if (OVRInput.Get(OVRInput.Button.SecondaryHandTrigger))
            {
                float pressedAmount = OVRInput.Get(OVRInput.Axis1D.SecondaryHandTrigger);
                gunLight.colorTemperature = Mathf.Lerp(20000f, 1500f, pressedAmount);
                gunLight.intensity = Mathf.Lerp(15f, 1000f, pressedAmount);
                gunLight.spotAngle = Mathf.Lerp(30f, 1f, pressedAmount);
                gunLight.innerSpotAngle = Mathf.Lerp(30f, 1f, pressedAmount);
            }
            else
            {
                gunLight.colorTemperature = 20000f; // Valor predeterminado cuando no se presiona el gatillo
                gunLight.intensity = 15f; // Valor predeterminado cuando no se presiona el gatillo
                gunLight.spotAngle = 30f; // Valor predeterminado cuando no se presiona el gatillo
                gunLight.innerSpotAngle = 25f; // Valor predeterminado cuando no se presiona el gatillo
            }
            
        }
    }
}
