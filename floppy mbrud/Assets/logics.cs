using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class logics : MonoBehaviour
{
    public int score;
    public Text scoretext;
    public GameObject gameoverpanel;
    public bool gameStarted = false;
    public GameObject startpanel;
    public GameObject exitbutton;
    private static bool pernah = false;
    public AudioSource ding;
    public AudioSource bgm;
    public bool isGameOver = false;

    void Start()
    {
    scoretext.gameObject.SetActive(false); 

    if (pernah)
    {
        StartGame(); 
    }

    }

    public void StartGame()
    {
    gameStarted = true;
    pernah = true;
    startpanel.SetActive(false);
    exitbutton.SetActive(false);
    scoretext.gameObject.SetActive(true); 
    bgm.Play();
    }
    

    [ContextMenu("Add Score")]
    public void AddScore(int scoretoadd)
    {
        if (isGameOver) return;

        score += scoretoadd;
        scoretext.text = score.ToString();
        ding.Play();
    }

    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameover()
    {
        if (isGameOver) return;

        isGameOver = true;
        gameoverpanel.SetActive(true);
        bgm.Stop();
    }

    public void ExitGame()
    {
    #if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false; // biar bisa dites langsung di Editor
    #else
    Application.Quit(); // ini yang jalan pas udah di-build jadi .exe
    #endif
    }
}
