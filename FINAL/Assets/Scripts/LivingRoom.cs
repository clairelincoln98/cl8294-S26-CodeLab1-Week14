using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LivingRoom : Location
{
    public string defaultText = "Fireplace";
    public string phase0Text = "There seems to be something in here, but you can't get past the metal screen.";
    public string phase1Text = "You see the glint of something metal, but you should put out the fire before reaching in.";
    public string phase2Text = "You're able to dig through the ashes. There's a key here.";
    public string takeItemText = "Take Key?";
public Vector2 buttonLocation = new Vector2(-683, -10);
public Vector2 itemButtonLocation = new Vector2(-445, -10);
public string itemText = "Take Key?";
 
//a function that determines what happens when the player enters the living room

    public override void OnEnter(GameManager gm) 
    {
        Debug.Log("NewOnEnter");
        //calls CreateButton from game manager and feeds it the location button and the button's default name text
        GameObject firePlace = ButtonCreator.instance.CreateButton(buttonLocation, defaultText);
        Button firePlaceButtonComp = firePlace.GetComponent<Button>();
        //has the button comp listen for a function to call when clicked
        firePlaceButtonComp.onClick.AddListener(() => RevealText(gm));
    }


    public void RevealText(GameManager gm)
    {
        //calls check items from game manager to see what items the player has
        gm.CheckItems();
        
        //sets the description text to the default fireplace response
        gm.locationDescriptionDisplay.text = phase0Text;
        
        //checks if the player has pliers
        if (gm.hasPliers == true)
        {
            //sets the description text to the next phase of fireplace response
            gm.locationDescriptionDisplay.text = phase1Text;
        }

        if (gm.hasWater == true)
        {
            //sets the description text to the next phase of fireplace response
            gm.locationDescriptionDisplay.text = phase2Text;
            //calls CreateButton from game manager to make the "take key" button
            GameObject keyButton = ButtonCreator.instance.CreateButton(itemButtonLocation, itemText);
            Button keyButtonComp = keyButton.GetComponent<Button>();
            //calls takeItem in game manager to add key to inventory when take key is pressed 
            keyButtonComp.onClick.AddListener(() => gm.TakeItem("Key"));
        }
    }
    
    
}
