using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnergyUI : MonoBehaviour
{
    public Image energyImage ;
    public Sprite[] energySprite;

    public static EnergyUI Instance {get ;private set;}
    public void ChangeEnergy(int EnergyCount)
    {
        energyImage.sprite = energySprite[EnergyCount];
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

}
