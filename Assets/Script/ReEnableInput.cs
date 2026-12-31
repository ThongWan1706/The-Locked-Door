using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs;

public class ReEnableInput : MonoBehaviour
{
    IEnumerator Start()
    {
        yield return null;   // wait for the old scene to finish closing
        yield return null;

        GetComponent<InputActionManager>().EnableInput();
    }
}