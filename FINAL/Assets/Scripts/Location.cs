using TMPro;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Location", menuName = "Scriptable Objects/Location")]
public class Location : ScriptableObject
{
    
    public enum LocationType
    {
        LivingRoom,
        Bathroom,
        Kitchen,
        Hallway
    }
    //scriptable object is something that can store data in fields
    public string name;
    
    public LocationType locationType;
    public string description; //description of room
    public Location northLocation; //locations
    public Location westLocation;
    public Location eastLocation;
    public Location southLocation;
    
    public Vector4 cameraColor;

    // public ButtonDef[] buttonList;

    public virtual void OnEnter(GameManager gm)
    {
        Debug.Log("BASE LOCATION: " + GetType().Name);
    }

    
    
    //TODO: A LIST OF SPECIAL INTERACTIONS FOR THIS PARTICULAR LOCATION THAT CORRELATES TO A BUTTON
    
    public Location instance;
    public void UpdateLocationDisplay(GameManager gm)
    {
        
        gm.locationNameDisplay.text = name;
        gm.locationDescriptionDisplay.text = description;
        gm.NorthButton.SetActive(northLocation != null); //calling the game manager to set the button active
        gm.EastButton.SetActive(eastLocation != null);
        gm.SouthButton.SetActive(southLocation != null);
        gm.WestButton.SetActive(westLocation != null);
        
    }
    
    public void ChangeCameraColor()
    
    {
        if (Camera.main != null) //checks if there is a camera
        {
            Camera.main.backgroundColor = cameraColor; //changes the background color of camera (background color of room)
        }
    
    }
    
}

