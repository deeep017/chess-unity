
using System;
using System.Collections.Generic;
using System.Net;
using System.Transactions;
using System.Xml.Linq;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Controller : MonoBehaviour
{
    public GameObject chesspiece;

    private GameObject[,] positions =  new GameObject[8,8];
    private GameObject[] playerBlack = new GameObject[24];
    private GameObject[] playerWhite = new GameObject[24];

    private string currentPlayer = "white";

    private bool gameOver = false;

    public Text WinnerText;
    public Text RestartText;

   
    public Game_Manager manager;
    public bool promote = false;

    public Sprite black_queen, black_knight;
    public Sprite white_queen, white_knight;

    public GameObject[] promotionArray;

    

    void Start()
    {
        
        playerWhite = new GameObject[]
        {
            Create("white_rookL",0,0),Create("white_knightL",1,0),Create("white_bishopL",2,0),Create("white_queen",3,0),Create("white_king",4,0),Create("white_bishopR",5,0),Create("white_knightR",6,0),Create("white_rookR",7,0)
            ,Create("white_pawn1",0,1),Create("white_pawn2",1,1),Create("white_pawn3",2,1),Create("white_pawn4",3,1),Create("white_pawn5",4,1),Create("white_pawn6",5,1),Create("white_pawn7",6,1),Create("white_pawn8",7,1)
        };

        playerBlack = new GameObject[]
        {
            Create("black_rookL",0,7),Create("black_knightL",1,7),Create("black_bishopL",2,7),Create("black_queen",3,7),Create("black_king",4,7),Create("black_bishopR",5,7),Create("black_knightR",6,7),Create("black_rookR",7,7)
            ,Create("black_pawn1",0,6),Create("black_pawn2",1,6),Create("black_pawn3",2,6),Create("black_pawn4",3,6),Create("black_pawn5",4,6),Create("black_pawn6",5,6),Create("black_pawn7",6,6),Create("black_pawn8",7,6)
        };

        //set all piece pos on the pos board
            
        for(int i = 0; i < playerBlack.Length; i++)
        {
            SetPosition(playerBlack[i]);
            SetPosition(playerWhite[i]);
        }
        
    }



    public GameObject Create(string name, int x, int y)
    {

        GameObject obj = Instantiate(chesspiece, new Vector3(0, 0, -1), Quaternion.identity);
        Chesssman cm = obj.GetComponent<Chesssman>(); //We have access to the GameObject, we need the script
        cm.name = name; //This is a built in variable that Unity has, so we did not have to declare it before
        cm.SetXBoard(x);
        cm.SetYBoard(y);
        cm.Activate(); //It has everything set up so it can now Activate()
        return obj;
    }

    public string promotedname = "queen";
    public void PromotionPiece(string name, int matrixX, int matrixY )
    {
        if (name == "white_pawn")
        {
            
            if(promotedname == "queen")
            {
                
                playerWhite = new GameObject[] { Create("white_queen", matrixX, matrixY) };
            }
            else if(promotedname == "knight")
            {
                Debug.Log("knight promo");
                playerWhite = new GameObject[] { Create("white_knightL", matrixX, matrixY) };
            }
            
        }

        else if(name == "black_pawn")
        {
            if (promotedname == "queen")
            {
                playerBlack = new GameObject[] { Create("black_queen", matrixX, matrixY) };
            }
            else if (promotedname == "knight")
            {
                Debug.Log("knight promo");
                playerBlack = new GameObject[] { Create("black_knightL", matrixX, matrixY) };
            }
           
        }

    }

    public void SetPosition(GameObject obj)
    {
        Chesssman cm = obj.GetComponent<Chesssman>();
        positions[cm.GetXBoard(), cm.GetYBoard()] = obj;
    }

    public void SetPositionEmpty(int x,int y)
    {
        positions[x, y] = null;
    }

    public GameObject GetPosition(int x,int y)
    {
        return positions[x, y];
    }

    public bool PositionOnBoard(int x,int y)
    {
        if (x < 0 || y < 0 || x >= positions.GetLength(0) || y >= positions.GetLength(1))
            return false;

        else
            return true;
    }

    public string getCurrentPlayer()
    {
        return currentPlayer;
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    public void NextTurn()
    {
        if (currentPlayer == "white")
        {
            currentPlayer = "black";

        }
        else
            currentPlayer = "white";
    }
    
    private void Update()
    {
        if(gameOver == true && Input.GetMouseButtonDown(0))
        {
            gameOver = false;
            
            manager.GetComponent<Game_Manager>().GameOverUI();
             
        }

        if(currentPlayer == "black")
        {
            
        }


    }
   

    public void Winner(string playerWinner)
    {
        gameOver = true;
        Debug.Log(playerWinner);
        
        WinnerText.GetComponent<Text>().text = playerWinner + " has Won!";
        //WinnerText.GetComponent<Text>().enabled = true;
        RestartText.GetComponent<Text>().text = " Press to Restart ";
        //RestartText.GetComponent<Text>().enabled = true;

    
    /*
        
        GameObject.FindGameObjectWithTag("WinnerText").GetComponent<Text>().text = playerWinner + " is the winner";

        GameObject.FindGameObjectWithTag("RestartText").GetComponent<Text>().enabled = true;
    */
    }

    //
    public Transform startPoint;
    public Transform endPoint;
    float c=0;
    public bool CheckObjectsBetweenPoints(int x1, int y1, int x2, int y2 ,string color,string side)
    {

        Vector3 a = new Vector3(0, 0, 0);
        Vector3 b = new Vector3(0, 0, 0);
        a = getCoord(x1, y1);
        b = getCoord(x2, y2);
        Debug.Log(a);
        Debug.Log(b);
        startPoint.position = a;
        endPoint.position = b;


        for(int i = 0;i < playerBlack.Length;i++)
        {
            if (!playerBlack[i].IsDestroyed())
            {
                if (a.x < playerBlack[i].transform.position.x && playerBlack[i].transform.position.x < b.x && playerBlack[i].transform.position.y == a.y)
                {
                    Debug.Log(playerBlack[i].name);
                    return true;
                }
                else if (b.x < playerBlack[i].transform.position.x && playerBlack[i].transform.position.x < a.x && playerBlack[i].transform.position.y == a.y)
                {
                    Debug.Log(playerBlack[i].name);
                    return true;
                }
            }
            if (!playerWhite[i].IsDestroyed())
            { 
                if (a.x < playerWhite[i].transform.position.x && playerWhite[i].transform.position.x < b.x && playerWhite[i].transform.position.y == b.y)
                {
                    Debug.Log(playerWhite[i].name);
                    return true;
                }
                else if (b.x < playerWhite[i].transform.position.x && playerWhite[i].transform.position.x < a.x && playerWhite[i].transform.position.y == b.y)
                {
                    Debug.Log(playerWhite[i].name);
                    return true;
                }
            }
            
        }

        Debug.Log("Ohh yess");
        return false;
    }

    public Vector3 getCoord(int xBoard, int yBoard)
    {

        float x = xBoard;
        float y = yBoard;

        x *= 0.66f;
        y *= 0.66f;

        x += -2.3f;
        y += -2.3f;
        return new Vector3(x, y, -1);
    }




    public void checkKingCheck()
    {
        if(currentPlayer == "white")
        {
            for (int p = 0; p < playerBlack.Length; p++)
            {
                if (playerBlack[p].activeSelf == true)
                {
                    playerBlack[p].GetComponent<Chesssman>().InitiateMovePlate(playerBlack[p].name);
                }

            }
        }
    }

    float[] Xarr = new float[20];
    float[] Yarr = new float[20];
    int q = 0;
    int w = 0;

    public void Drilling(float x,float y)
    {
        Xarr[q++] = x;
        Yarr[q++] = y;
    }


}


