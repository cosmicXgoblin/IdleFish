using LiteNetLib;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using static UnityEngine.Audio.ControlContext;
using System.Collections;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private playerState _playerState;
    private gameState _gameState;
    [SerializeField] private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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



    // just for testing:
    public void OnClickGoFish(float rodLevel)
    {
        StartCoroutine("Go Fish", 5);
    }

    private IEnumerator GoFish(float waitingTime)
    {
        yield return new WaitForSeconds(waitingTime);
        //float rng = Rng(0, currentPlayerHere.Rod.Level);
        //float rng = Rng(0, player.rod.level);
    }

    private float Rng(float min, float max)
    {
        float rng = Random.Range(min, max);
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
