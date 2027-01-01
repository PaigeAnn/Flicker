using UnityEngine;

public class Player : MonoBehaviour
{
    /*Notes about what the player needs to do: (and other things that need to be done in the game)
 
    Movement: Left and Right, jump, crouch/crawl, push/drag objects, climb ladders/objects, run vs. walk*
    anims - idle, walk, run, jump, crouch, push/drag, climb, collect, die, get dimmer, explode, etc.

    
    LIGHT MECHANIC - the player is a lamp, has a max light intensity that it starts with, gradually gets lower over time (timer based decrease, point based increase*)
                     collecting too many can make the player overheat and explode, the goal is to get to the roof without going out completely or exploding 
                     the dimmer the player, the harder it is to navigate because the player is the light source of the game

   *Collection of sprites (probably in another script, just keeping notes here for now): -effects the light intensity, resets it to max, if collected too close to max character gets overheated.  
                                                                                         -first overheat- character cracks, second it gets worse, third it explodes and dies.  
                                                                                         -The player can also die if the light runs out completely.  

    RUN VS WALK - (temporary speed boosts) - makes the light run out at a faster  rate but allows the player to move faster, and jump higher.  helps in a pinch, but makes the player more vulnerable to losing light and dying

    UI? Maybe a light meter so you can visually see how much light you have left aside from the light getting dimmer - also a visualization of the overheating somehow



    Start is called once before the first execution of Update after the MonoBehaviour is created

    */
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
