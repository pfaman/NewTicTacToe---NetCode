using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{

    [SerializeField] private Transform playerSfxSound;
    [SerializeField] private Transform winSfxSound;
    [SerializeField] private Transform loseSfxSound;

    private void Start()
    {
        GameManager.Instance.OnPlaceObject += GameManager_OnPlaceObject;
        GameManager.Instance.OnGameWin += GameManager_OnGameWin;
    }

    private void GameManager_OnGameWin(object sender, GameManager.OnGameWinEventArgs e)
    {
        if(GameManager.Instance.GetLocalPlayerType() == e.winPlayerType)
        {
            Transform sfxTransform = Instantiate(winSfxSound);
            Destroy(sfxTransform.gameObject, 5f);
        }
        else
        {
            Transform sfxTransform = Instantiate(loseSfxSound);
            Destroy(sfxTransform.gameObject, 5f);
        }
    }

    private void GameManager_OnPlaceObject(object sender, EventArgs e)
    {
        Transform sfxTransform = Instantiate(playerSfxSound);
        Destroy(sfxTransform.gameObject, 5f);
    }
}
