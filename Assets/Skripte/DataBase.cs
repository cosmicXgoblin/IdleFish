using System.Collections.Generic;
using UnityEngine;

public class DataBase : MonoBehaviour
{
    public static DataBase instance;

    public List<FishSO> allFish;

    private void Start()
    {
        if (instance == null)
            instance = this;
        else Destroy(this);
    }
}
