// using UnityEngine;

// public class SinAndCosineExample : MonoBehaviour
// {
//     float timeValue;
//     public float speed;
//     public float radius;
//     public float directions;
//     public float degrees;

//     void Start()
//     {
//         timeValue = 0;
//         InvokeRepeating(nameof(Fire), 1, 2f);
//     }

//     [ContextMenu("Fire Projectile")]
//     private void Fire()

//     {
//         foreach (var angle in GetAngles())
//         {
//             var projectile = Instantiate(prefab, this.transform.position, Quaternion.identity);
//             var actualRadians = angle * Mathf.Deg2Rad;
//             projectile.direction = new Vector3(Mathf.Cos(actualRadians), Mathf.Sin(actualRadians), 0);
//             projectile.name = $"Projectile Angle {angle}";
//         }
//     }

//     public float[] GetAngles()

//     {
//         var angles = new float[directions];
//         angles[0] = 0;
//         var currentAngle = 0f;
//         var degDrag = degrees / directions;
//         for (int i = 1; i < directions; i++)
//         {
//             currentAngle += degDrag;
//             angles[i] = currentAngle;
//         }
//         return angles;
//     }
//         void Update()
//     {
//         timeValue += Time.deltaTime * speed;

//         this.transform.position = new Vector3(Mathf.Cos(timeValue) * radius, Mathf.Sin(timeValue) *radius, 0);
//     }
// }
