using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class MinuteSocket : XRSocketInteractor
{
    [Header("현재오브잭트")]
    [SerializeField]
    GameObject abc;
    [SerializeField]
    Collider coll;

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        args.interactableObject.transform.gameObject.SetActive(false);
        abc.SetActive(true);
        coll.enabled = false;
    }
}
