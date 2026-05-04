using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.WSA;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI locationNameDisplay;
    public TextMeshProUGUI locationDescriptionDisplay;
    public Location startingLocation;
    

    public Location currentLocation;

    public GameObject NorthButton;
    public GameObject EastButton;
    public GameObject SouthButton;
    public GameObject WestButton;

    public GameObject fireplace;
    public GameObject desk;
    public GameObject bath;
    public GameObject cabinent;
    public GameObject crack;
    public GameObject frontdoor;
    
    public GameManager instance;
    public bool hasPliers;
    public bool isCut;
    public bool hasWater;
    public bool hasFlashlight;
    public bool hasKey;

    public GameObject locationButton;
    
    // A dictionary to represent what items they have.
    private Dictionary<string, string> itemsOwned = new Dictionary<string, string>();
    
    private Dictionary<string, string> storyTagsCollected = new Dictionary<string, string>();
   
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        if (instance == null)
        {
            instance  = this;
            DontDestroyOnLoad(gameObject);
        }

        else
        {
            Destroy(gameObject);
        }
        //changes in code you make to SO persist after play mode
        Debug.Log("Current location:" + startingLocation);
        
       locationNameDisplay.text = startingLocation.name;
       locationDescriptionDisplay.text = startingLocation.description;
        
        startingLocation.UpdateLocationDisplay(this);
        currentLocation = startingLocation;

    }


    //key for which int matches with which direction (parameters for button to act upon)
    //North = 0
    //E = 1
    //W = 2
    //S = 3

    //what happens when you hit a direction button
    public void MoveDirection(int direction)
    {
       
        //ShowLocationButton(); 
        if (direction == 0) //north
        {
            //sets the south location of this location's north location to the current position
            currentLocation.northLocation.southLocation = currentLocation; 
            currentLocation = currentLocation.northLocation;
            
        }

        if (direction == 1) //east
        {
            currentLocation.eastLocation.westLocation = currentLocation;
            currentLocation = currentLocation.eastLocation;
        }

        if (direction == 2) //west
        {
            currentLocation.westLocation.eastLocation = currentLocation;
            currentLocation = currentLocation.westLocation;
        }
        if (direction == 3) //south
        {
            currentLocation.southLocation.northLocation = currentLocation;
            currentLocation = currentLocation.southLocation;
        }
        currentLocation.UpdateLocationDisplay(this);
        //Debug.Log("Current location:" + currentLocation);
        currentLocation.ChangeCameraColor(); //calls on location to change the camera color based on the current location's values
        currentLocation.OnEnter(this);
    }
    
    //____________________BACKGROUND COLOR______________________________
    public void ChangeBackgroundColor() //calls a function in Location script that updates the background color
    {
        currentLocation.ChangeCameraColor();
    }
    
   
   
    
    //______________________ITEM LOGIC________________________________________
    
    
   //calls grabitem to add item to dictionary
    public void TakeItem(string itemName) 
        //***this as a separate function probably wasn't necessary, but maybe it would help if the itemText changes
    {
        //calls grab item and sets the parameter itemText to You Have:
        GrabItem(itemName, "You have: "); 
    } 
    
    //adds the item and its text to the dictionary
    public void GrabItem(string itemName,  string itemText) //adds
    {
        itemsOwned.Add(itemName, itemText); 
        //checks the item
        Debug.Log(itemName); 
        //changes the description display to "You Have: <item>"
        locationDescriptionDisplay.text = itemText + itemName; 
        // Debug.Log("You have" + itemName);
    }
    
    
    //ASSIGN ITEMS TO INTEGER IDs
    //PLIERS = 0
    //WATER = 2
    
    public void CheckItems() //checks through the player inventory and sets certain conditions to true
    {
        //runs through itemsOwned to check each item in dictionary
      if(itemsOwned.ContainsKey("Pliers"))
      {
          hasPliers = true;
      }
      
      //runs through itemsOwned to check each item in dictionary
      if(itemsOwned.ContainsKey("Water"))
      {
          hasWater = true;
      }

      if (itemsOwned.ContainsKey("Key"))
      {
          hasKey = true;
      }
      
      if(itemsOwned.ContainsKey("Flashlight"))
      {
          hasFlashlight = true;
      }



    }
    
    //TODO: Create an ON Enter function in Location to get overridden
    //TODO: Create extensions from Location that are specific 
    //TODO: In SpecificLocation, overide the on etner and on exit
    //TOD0: Button Action function that handles the button behavior 
    
    
    
    
    
    
    
    
    
    
    
    
    //____________________DICTIONARY LOGIC________________________________
    
    
    // public void AddLocation()
    // {
    //    
    // }
    //
    // public void ReplaceLocation()
    // {
    //    
    // }
    
    //What happens when the player clicks the UseItem button
    // public void UseItemButton(string itemName)
    // {
    //     //checks if we have that item
    //     bool hasItem = itemsOwned.ContainsKey(itemName);
    //     if (hasItem)
    //     {
    //         UnlockItem();
    //     }
    //
    //     else
    //     {
    //         
    //     }
    //     
    // }
    

    // //THIS ONE DOES USE DICTIONARY LOGIC
    // public void UnlockItem()
    // {
    //    
    //     //TODO: ACTIVE YES OR NO BUTTON
    // }

    //
    // public void ShowItenButton()
    // {
    //     //TODO: Make the take item button appear when the location becomes unlocked.
    // }
    //

   
    
 
    
    

   

    
}
