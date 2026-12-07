using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Projectile
{
    public class ProjectileComponent : MonoBehaviour
    {
        private float initialSpeed = 3000f;
        private Vector3 initialVelocity = new Vector3(0f , 0f , 0f);
        private Rigidbody projectileRigidbody;
        
        void OnEnable()
        {
            projectileRigidbody = GetComponent<Rigidbody>();
        }
    }
}
