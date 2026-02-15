using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameCtrl : MonoBehaviour
{
    public enum GameState
    {
        TITLE,
        GAMEMAIN,
        CLEAR,
        GAMEOVER
    };
    private GameState gamestate = GameState.TITLE;

    delegate void gameProc();
    Dictionary<GameState, gameProc> gameProcList;

    // Start is called before the first frame update
    void Start()
    {
        gameProcList = new Dictionary<GameState, gameProc> {
            { GameState.TITLE, Title },
            { GameState.GAMEMAIN, GameMain},
            { GameState.CLEAR, Clear},
            { GameState.GAMEOVER, GameOver},
        };
        gamestate = GameState.TITLE;
    }

    // Update is called once per frame
    void Update()
    {
        gameProcList[gamestate]();
    }

    private void Title()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            gamestate = GameState.GAMEMAIN;
//            StageCtrl.Instance.StageStart();
        }
    }
    private void GameMain()
    {
    }
    private void Clear()
    {
    }
    private void GameOver()
    {
    }
}
