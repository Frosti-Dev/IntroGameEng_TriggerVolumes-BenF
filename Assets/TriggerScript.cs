using UnityEngine;

public class TriggerScript : MonoBehaviour
{

    public Light LightN;
    public Light LightE;
    public Light LightS;
    public Light LightW;

    private void OnTriggerEnter(Collider other)
    {
        LightN.enabled = true;
        LightE.enabled = true;
        LightS.enabled = true;
        LightW.enabled = true;
    }

    private void OnTriggerStay(Collider other)
    {
        LightN.color = Color.green;
        LightE.color = Color.green;
        LightS.color = Color.green;
        LightW.color = Color.green;
    }

    private void OnTriggerExit(Collider other)
    {
        LightN.enabled = false;
        LightE.enabled = false;
        LightS.enabled = false;
        LightW.enabled = false;
    }

}
