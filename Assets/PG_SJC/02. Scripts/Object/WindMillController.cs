using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jc
{
    public class WindMillController : MonoBehaviour
    {
        private void Update()
        {
            transform.Rotate(Vector3.right, 30f *Time.deltaTime);
        }
    }
}