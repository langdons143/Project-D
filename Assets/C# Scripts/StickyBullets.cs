// Sarah Hannah Langdon
// 2026-29-11
// Advanced Unity Programming
// https://www.youtube.com/watch?v=F20Sr5FlUlE
// THROWING Grenades, Knives and Other Objects - Unity Tutorial

using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ProjectileAddon : MonoBehaviour
{
    private Rigidbody rb;
    private bool targetHit;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (targetHit)
        {
            return;
        }
        else
        {
            targetHit = true;
        }

        // make sure projectile sticks to the target\rb.isKinematic = true;
        rb.isKinematic = true;

        // make sure projectile sticks to the target
        transform.SetParent(collision.transform);
    }
}
