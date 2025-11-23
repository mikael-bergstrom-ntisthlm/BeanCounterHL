using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BönMats : MonoBehaviour
{
  public Material[] bönMats;
  public GameObject beanContainer;
  public int bön;

  void Start()
  {
    foreach (MeshRenderer renderer in beanContainer.GetComponentsInChildren<MeshRenderer>())
    {
      if (renderer.gameObject.name.Contains("Bean"))
      {
        bön++;
        int x = Random.Range(0, bönMats.Length);
        renderer.material = bönMats[x];
      }
    }
    Debug.Log("Amount of colored beans:   " + bön);
  }
}
