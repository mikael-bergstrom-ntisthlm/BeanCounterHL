using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeanReplacer : MonoBehaviour
{
  [SerializeField]
  GameObject beanContainer;

  [SerializeField]
  GameObject beanPrefab;

  [SerializeField]
  Material[] beanMaterials;

  void Start()
  {
    foreach (MeshRenderer renderer in beanContainer.GetComponentsInChildren<MeshRenderer>())
    {
      if (renderer.gameObject.name.Contains("Bean"))
      {
        GameObject nBean = Instantiate(beanPrefab,
          renderer.gameObject.transform.position,
          renderer.gameObject.transform.rotation
        );
        nBean.transform.parent = renderer.gameObject.transform.parent;
        
        int n = Random.Range(0, beanMaterials.Length);
        nBean.GetComponent<MeshRenderer>().material = beanMaterials[n];

        Destroy(renderer.gameObject);
      }
    }
  }
}
