using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace GameFramework.Projectile
{
    public class ProjectileComponent : MonoBehaviour
    {
        private float initialSpeed = 3000f;
        private Vector3 initialDirection = new Vector3(0f , 0f , 0f);
        private Rigidbody projectileRigidbody;
        private ProjectileData projectileData;
        
        void OnEnable()
        {
            // 数据读取
            if (projectileData == null)
            {
                projectileData = GetComponent<ProjectileData>();
                if (projectileData == null)
                {
                    Debug.LogError("Projectile Error: 无法获取 ProjectileData 脚本组件");
                    return;
                }
            }

            if (projectileRigidbody == null)
            {
                projectileRigidbody = gameObject.AddComponent<Rigidbody>();
                projectileRigidbody.isKinematic = true;
                if (projectileRigidbody == null)
                {
                    Debug.LogError("Projectile Error: 无法获取到自身 Rigidbody 组件");
                    return;
                }
            }
        }

        void OnDisable()
        {
            if (projectileRigidbody != null) projectileRigidbody.isKinematic = false;
        }

        #region 发射物射击
        public void ProjectileShoot(Vector3 shootDirection)
        {
            initialDirection = shootDirection;
            projectileRigidbody.velocity = initialDirection * initialSpeed;
        }
        #endregion

        #region 发射物销毁
        void OnCollisionEnter(Collision collision)
        {
            gameObject.SetActive(false);
        }
        #endregion
    }
}
