using UnityEngine;
using System.Collections.Generic;

public class PlayerSwitcher : MonoBehaviour
{
    public List<GameObject> myTeamPlayers; 
    public GameObject indicator; 
    private int currentPlayerIndex = 0;

    void Start()
    {
       
        for (int i = 0; i < myTeamPlayers.Count; i++)
        {
            PlayerController pc = myTeamPlayers[i].GetComponent<PlayerController>();
            if (i == 0)
            {
                pc.isAI = false; 
                pc.enabled = true;
            }
            else
            {
                pc.isAI = true; 
                pc.enabled = true; 
            }
        }
        UpdateIndicator();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            SwitchToNextPlayer();
        }

        if (indicator != null && myTeamPlayers.Count > 0)
        {
            indicator.transform.position = myTeamPlayers[currentPlayerIndex].transform.position + Vector3.up * 0.8f;
        }
    }

    public void SwitchToNextPlayer()
    {
        
        SetPlayerAI(currentPlayerIndex, true);

       
        currentPlayerIndex = (currentPlayerIndex + 1) % myTeamPlayers.Count;

       
        SetPlayerAI(currentPlayerIndex, false);
    }

    public void SwitchToPlayer(GameObject playerObj)
    {
        
        if (!myTeamPlayers.Contains(playerObj)) return; 

        
        SetPlayerAI(currentPlayerIndex, true);

        
        currentPlayerIndex = myTeamPlayers.IndexOf(playerObj);
        SetPlayerAI(currentPlayerIndex, false);
    }

    private void SetPlayerAI(int index, bool aiState)
    {
        PlayerController pc = myTeamPlayers[index].GetComponent<PlayerController>();
        pc.isAI = aiState;
        
        
        pc.GetComponent<Rigidbody2D>().velocity = Vector2.zero; 
        
        
        if (aiState) 
        {
            PlayerPass pass = myTeamPlayers[index].GetComponent<PlayerPass>();
            if (pass != null) pass.HidePassIndicator();
        }
    }

    public void ClearIndicators()
    {
        foreach (var player in myTeamPlayers)
        {
            PlayerPass pass = player.GetComponent<PlayerPass>();
            if (pass != null) pass.HidePassIndicator();
        }
    }
    
    private void UpdateIndicator()
    {
        
    }
}
