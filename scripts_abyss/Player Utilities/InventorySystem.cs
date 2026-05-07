using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    //weapon switching
    public int weaponIndex = 0;
    KeyCode[] Keycodes = { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8 };

    //weapons in inventory
    List<int> weapons = new List<int>();

    private void Start()
    {
        weapons.Add(0);
        weapons.Add(1);
        weapons.Add(2);

        weapons.Sort();

        SelectWeapon(); //select the first weapon on loading
    }

    private void Update()
    {
        int previousWeapon = weaponIndex; //the previous weapon held by P48

        //sort the weapons list
        weapons.Sort();

        //weapon scrolling
        if(Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            weaponIndex++;
            weaponIndex = weaponIndex % weapons.Count; //makes sure the scrolling doesn't go over the number of weapons
        }

        else if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            if (weaponIndex <= 0)
            {
                weaponIndex = weapons.Count - 1;
            }

            else
            {
                weaponIndex--;
            }
        }

        for (int i = 0; i < Keycodes.Length; i++)
        {
            if (Input.GetKeyDown(Keycodes[i]))
            {
                weaponIndex = weapons.IndexOf(i);
            }
        }

        if (weaponIndex < 0)
        {
            weaponIndex = previousWeapon;
        }
        


        //switch weapon
        if (previousWeapon != weaponIndex)
        {
            SelectWeapon();
        }
    }

    void SelectWeapon()
    {
        int selectedWeapon = 0;


        for (int i = 0; i < weapons.Count; i++)
        {
            if (i == weaponIndex)
            {
                selectedWeapon = weapons[i];
            }
        }

        int j = 0;

        foreach (Transform weapon in transform)
        {
            if(j == selectedWeapon)
            {
                weapon.gameObject.SetActive(true);
            }

            else
            {
                weapon.gameObject.SetActive(false);
            }

            j++;
        }
    }

    public void AddWeapon(int weapon)
    {
        bool isTheWeaponInInventory = false;

        foreach (int i in weapons)
        {
            if(i == weapon)
            {
                isTheWeaponInInventory = true;
            }
        }

        if (!isTheWeaponInInventory)
        {
            weapons.Add(weapon);
        }
    }
}
