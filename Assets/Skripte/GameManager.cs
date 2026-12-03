using LiteNetLib;
using System.Collections;
using System.Collections.Generic;
using Unity.Multiplayer.PlayMode;
using UnityEditor.PackageManager;
using UnityEngine;
using static UnityEngine.Audio.ControlContext;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("References")]
    [SerializeField] private GameObject _database;

    private playerState _playerState;
    private gameState _gameState;

    [Header("FOR TESTING ONLY")]
    // gehört woanders hin
    [SerializeField] private GameObject player;
    [SerializeField] private List<FishSO> _catchableFish;


    //only for testing
    [SerializeField] private int _rodLevel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
            instance = this;
        else Destroy(this);
    }

    void Update()
    {
        if (_gameState == gameState.isPaused)
            return;

        //if (currentPlayerHere.isFishing)
        if (_playerState == playerState.isFishing)
        {
            //StartCoroutine(GoFish, currentPlayerHere.Rod.WaitingTime);
            //StartCoroutine(GoFish, player.GetComponent<GameObject>());
        }
    }

    //private IEnumerator GoFish(float waitingTime)
    //{
    //    yield return new WaitForSeconds(waitingTime);
    //    //float rng = Rng(0, currentPlayerHere.Rod.Level);
    //    //float rng = Rng(0, player.rod.level);
    //}

    #region testing
    
    // just for testing:
    public void OnClickGoFish(int _rodLevel)
    {
        StartCoroutine("GoFish", 0);
    }

    public IEnumerator GoFish(float waitingTime)
    {
        // do u have to check everytime? no. you can just implement a OnChangeEvent for the case of upgrading the old rod!
        CheckAvailableFish();

        int catchedFishRng = Rng(0, _catchableFish.Count);
        Debug.Log("You catched: " + _catchableFish[catchedFishRng].name);

        yield return new WaitForSeconds(waitingTime);
    }


    private void CheckAvailableFish()
    {
        _catchableFish = new List<FishSO>();

        for (int i = 0; i < DataBase.instance.allFish.Count; i++)
        {
            // check RodLevel from fishie
            // if required RodLevel is equal or under own
            // add it to the catchable List
            //Debug.Log(DataBase.instance.allFish[i]);
            if (DataBase.instance.allFish[i].rodLevel <= _rodLevel)
                _catchableFish.Add(DataBase.instance.allFish[i]);
        }

    }

    #endregion 

    private int Rng(int min, int max)
    {
        int rng = Random.Range(min, max); 
        return rng;
    }

    enum gameState
    {
        isPaused
    }

    enum playerState
    {
        isFishing,
        isAway,
        isOffline
    }
}
