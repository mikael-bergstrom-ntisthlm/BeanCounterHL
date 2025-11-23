using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeanFactory : MonoBehaviour
{
  [SerializeField]
  GameObject beanPrefab;

  [SerializeField]
  int dimension = 8;

  [SerializeField]
  float distance = 0.3f;

  // Start is called before the first frame update
  void Start()
  {
    for (int y = 0; y < dimension; y++)
    {
      for (int x = 0; x < dimension; x++)
      {
        for (int z = 0; z < dimension; z++)
        {
          Vector3 pos = new Vector3(
            transform.position.x - dimension * distance/2 + x * distance,
            transform.position.y - dimension * distance/2 + y * distance,
            transform.position.z - dimension * distance/2 + z * distance
          );

          GameObject nbean = Instantiate(beanPrefab, pos, Quaternion.identity);

          nbean.transform.parent = this.transform;

        }
      }
    }
  }

}
