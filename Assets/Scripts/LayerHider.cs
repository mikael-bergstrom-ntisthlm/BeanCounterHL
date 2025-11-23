using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LayerHider : MonoBehaviour
{
  [SerializeField]
  GameObject[] layers;

  [SerializeField]
  private int visibleLayers = 1;

  private void Start()
  {
    visibleLayers = Math.Min(visibleLayers, layers.Length);
    UpdateVisibility();
  }

  public void Interact()
  {
    visibleLayers--;
    if (visibleLayers < 1) visibleLayers = layers.Length;
    UpdateVisibility();
  }

  private void UpdateVisibility()
  {
    for (int i = 1; i <= layers.Length; i++)
    {
      if (i <= visibleLayers)
      {
        layers[i-1].SetActive(true);
      }
      else
      {
        layers[i-1].SetActive(false);
      }
    }
  }
}
