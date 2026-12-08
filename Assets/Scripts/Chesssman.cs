using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Chesssman : MonoBehaviour
{
    public GameObject controller;
    public GameObject movePlate;

    private int xBoard = -1;
    private int yBoard = -1;

    private string player;

    public Sprite  black_queen, black_bishop, black_rook, black_pawn, black_king, black_knight;
    public Sprite  white_queen, white_bishop, white_rook, white_pawn, white_king, white_knight;

    public GameObject mp;
    public MovePlate mps;
    public GameObject omg;


    public Controller shit;
    int x1, x2, y1, y2;
    public bool isSomeonebw;
    public bool trueWhiteVirginity = false;
    public bool trueBlackVirginity = false;
    public string castle;


    public bool Drill = false;



    public bool canCastle = false;
    private void Start()
    {
        shit = GameObject.FindGameObjectWithTag("GameController").GetComponent<Controller>();
        mps = GameObject.FindGameObjectWithTag("MovePlate").GetComponent<MovePlate>();
    }


    public void Activate()
    {
        controller = GameObject.FindGameObjectWithTag("GameController");
        
        SetCoords();//setting the pos
        switch (this.name)
        {
                case "black_queen": this.GetComponent<SpriteRenderer>().sprite = black_queen; player = "black"; break;
                case "black_king": this.GetComponent<SpriteRenderer>().sprite = black_king; player = "black"; break;
                case "black_bishopL": this.GetComponent<SpriteRenderer>().sprite = black_bishop; player = "black"; break;
                case "black_bishopR": this.GetComponent<SpriteRenderer>().sprite = black_bishop; player = "black"; break;
                case "black_rookL": this.GetComponent<SpriteRenderer>().sprite = black_rook; player = "black"; break;
                case "black_rookR": this.GetComponent<SpriteRenderer>().sprite = black_rook; player = "black"; break;
                case "black_knightL": this.GetComponent<SpriteRenderer>().sprite = black_knight; player = "black"; break;
                case "black_knightR": this.GetComponent<SpriteRenderer>().sprite = black_knight; player = "black"; break;
                case "black_pawn1": this.GetComponent<SpriteRenderer>().sprite = black_pawn; player = "black"; break;
                case "black_pawn2": this.GetComponent<SpriteRenderer>().sprite = black_pawn; player = "black"; break;
                case "black_pawn3": this.GetComponent<SpriteRenderer>().sprite = black_pawn; player = "black"; break;
                case "black_pawn4": this.GetComponent<SpriteRenderer>().sprite = black_pawn; player = "black"; break;
                case "black_pawn5": this.GetComponent<SpriteRenderer>().sprite = black_pawn; player = "black"; break;
                case "black_pawn6": this.GetComponent<SpriteRenderer>().sprite = black_pawn; player = "black"; break;
                case "black_pawn7": this.GetComponent<SpriteRenderer>().sprite = black_pawn; player = "black"; break;
                case "black_pawn8": this.GetComponent<SpriteRenderer>().sprite = black_pawn; player = "black"; break;
                

                case "white_queen": this.GetComponent<SpriteRenderer>().sprite = white_queen; player = "white"; break;
                case "white_king": this.GetComponent<SpriteRenderer>().sprite = white_king; player = "white"; break;
                case "white_bishopL": this.GetComponent<SpriteRenderer>().sprite = white_bishop; player = "white"; break;
                case "white_bishopR": this.GetComponent<SpriteRenderer>().sprite = white_bishop; player = "white"; break;
                case "white_rookL": this.GetComponent<SpriteRenderer>().sprite = white_rook; player = "white"; break;
                case "white_rookR": this.GetComponent<SpriteRenderer>().sprite = white_rook; player = "white"; break;
                case "white_knightL": this.GetComponent<SpriteRenderer>().sprite = white_knight; player = "white"; break;
                case "white_knightR": this.GetComponent<SpriteRenderer>().sprite = white_knight; player = "white"; break;
                case "white_pawn1": this.GetComponent<SpriteRenderer>().sprite = white_pawn; player = "white"; break;
                case "white_pawn2": this.GetComponent<SpriteRenderer>().sprite = white_pawn; player = "white"; break;
                case "white_pawn3": this.GetComponent<SpriteRenderer>().sprite = white_pawn; player = "white"; break;
                case "white_pawn4": this.GetComponent<SpriteRenderer>().sprite = white_pawn; player = "white"; break;
                case "white_pawn5": this.GetComponent<SpriteRenderer>().sprite = white_pawn; player = "white"; break;
                case "white_pawn6": this.GetComponent<SpriteRenderer>().sprite = white_pawn; player = "white"; break;
                case "white_pawn7": this.GetComponent<SpriteRenderer>().sprite = white_pawn; player = "white"; break;
                case "white_pawn8": this.GetComponent<SpriteRenderer>().sprite = white_pawn; player = "white"; break;
        }
        
    }


    public void SetCoords()
    {
        float x = xBoard;
        float y = yBoard;

        x *= 0.66f;
        y *= 0.66f;

        x += -2.3f;
        y += -2.3f;

        this.transform.position = new Vector3(x, y, -1.0f);

    }

    public int GetXBoard()
    {
        return xBoard;
    }
    public int GetYBoard()
    {
        return yBoard;
    }
    public void SetXBoard(int x)
    {
        xBoard = x;
    }
    public void SetYBoard(int y)
    {
        yBoard = y;
    }

    private void OnMouseUp()
    {
        //mps is a random name

        
        if (this.name == "white_king" && mps.whiteVirgin == true)
        {
            if (mps.whiteLrookVirgin == true)
            {
                x1 = 4; y1 = 0; x2 = 0; y2 = 0;
                isSomeonebw = shit.CheckObjectsBetweenPoints(x1, y1, x2, y2, "white", "L");
                if (!isSomeonebw)
                {
                    trueWhiteVirginity = true;
                    canCastle = true;
                    castle = "left";
                    Debug.Log("trueWhiteVirginity = "+ trueWhiteVirginity);
                }
                canCastle = false;
            }
            if (mps.whiteRrookVirgin == true)
            {
                x1 = 4; y1 = 0; x2 = 7; y2 = 0;
                isSomeonebw = shit.CheckObjectsBetweenPoints(x1, y1, x2, y2, "white", "R");
                if (!isSomeonebw)
                {
                    canCastle = true;   
                    trueWhiteVirginity = true;
                    castle = "right";
                    Debug.Log("trueWhiteVirginity = " + trueWhiteVirginity);
                }
                canCastle = false;  
            }
            
        }


        if (this.name == "black_king" && mps.blackVirgin == true )
        {
            if (mps.blackLrookVirgin == true)
            {
                x1 = 4; y1 = 7; x2 = 0; y2 = 7;
                isSomeonebw = shit.CheckObjectsBetweenPoints(x1, y1, x2, y2, "black", "L");
                if (!isSomeonebw)
                {
                    trueBlackVirginity = true;
                    canCastle = true;
                    castle = "left";
                    Debug.Log(trueBlackVirginity);
                }
                canCastle= false;
            }
            if (mps.blackRrookVirgin == true)
            {
                x1 = 4; y1 = 7; x2 = 7; y2 = 7;
                isSomeonebw = shit.CheckObjectsBetweenPoints(x1, y1, x2, y2, "black", "R");
                if (!isSomeonebw)
                {
                    trueBlackVirginity = true;
                    canCastle= true;
                    castle = "right";
                    Debug.Log(trueBlackVirginity);
                }
                canCastle = false;
            }
         
        }

        if (!controller.GetComponent<Controller>().IsGameOver() && controller.GetComponent<Controller>().getCurrentPlayer() == player)
        {
            DestryMoveMovePlate();

            InitiateMovePlate(controller.name);
        }

    }
    private void Update()
    {
        if(mps.blackVirgin == false)
        {
            Debug.Log("YES UP");
            trueBlackVirginity = false;
        }
        if(mps.whiteVirgin == false) 
        {
            Debug.Log("YES UPdated");
            trueWhiteVirginity = false;
        }
    }
    public void DestryMoveMovePlate()
    {
        GameObject[] movePlates = GameObject.FindGameObjectsWithTag("MovePlate");
        for(int i=0;i<movePlates.Length;i++)
        {
            Destroy(movePlates[i]);
        }
    }


    public void InitiateMovePlate(string name)
    {
        switch(name)
        {
            case "black_queen":
            case "white_queen":
                LineMovePlate(1, 0);
                LineMovePlate(0, 1);
                LineMovePlate(1, 1);
                LineMovePlate(-1, 0);
                LineMovePlate(0, -1);
                LineMovePlate(-1, -1);
                LineMovePlate(-1, 1);
                LineMovePlate(1, -1);
                break;


            case "black_knightL":
            case "black_knightR":
            case "white_knightL":
            case "white_knightR":
                LMovePlate();
                break;

            case "black_bishopL":
            case "black_bishopR":
            case "white_bishopL":
            case "white_bishopR":
                LineMovePlate(1 , 1);
                LineMovePlate(-1, 1);
                LineMovePlate(1 ,-1);
                LineMovePlate(-1,-1);
                    break;

            case "black_king":
                SurroundMovePlate("black");break;
            case "white_king":
                SurroundMovePlate("white");
                break;

            case "black_rookL":    
            case "black_rookR":    
            case "white_rookL":
            case "white_rookR":
                LineMovePlate(1,0);
                LineMovePlate(0,1);
                LineMovePlate(-1,0);
                LineMovePlate(0,-1);
                break;

            case "black_pawn1":
            case "black_pawn2":
            case "black_pawn3":
            case "black_pawn4":
            case "black_pawn5":
            case "black_pawn6":
            case "black_pawn7":
            case "black_pawn8":
            case "black_pawn":
                if(yBoard == 6)
                {
                    PawnMovePlate(xBoard, yBoard - 1, "black_pawn",false,false);
                    PawnMovePlate(xBoard, yBoard - 2, "black_pawn",true, false);

                }
                else if(yBoard == 1)
                {
                    Debug.Log("black promotion");
                    PawnMovePlate(xBoard, yBoard - 1, "black_pawn", false,true);

                }
                else
                PawnMovePlate(xBoard,yBoard - 1,"black_pawn", false, false);
                break;

            case "white_pawn1":
            case "white_pawn2":
            case "white_pawn3":
            case "white_pawn4":
            case "white_pawn5":
            case "white_pawn6":
            case "white_pawn7":
            case "white_pawn8":
            case "white_pawn":
                if(yBoard == 1)
                {
                    PawnMovePlate(xBoard, yBoard + 1, "white_pawn", false, false);
                    PawnMovePlate(xBoard, yBoard + 2, "white_pawn", true, false);

                }
                else if (yBoard == 6)
                {
                    Debug.Log("white promotion");
                    PawnMovePlate(xBoard, yBoard + 1, "black_pawn", false, true);

                }
                else
                PawnMovePlate(xBoard, yBoard + 1, "white_pawn", false, false);
                break;
            
                
        }
    }


    public void LineMovePlate(int xIncrement, int yIncrement)
    {
        Controller con = controller.GetComponent<Controller>();

        int x = xBoard + xIncrement;
        int y = yBoard + yIncrement;

        while(con.PositionOnBoard(x,y) && con.GetPosition(x,y) == null) 
        {
            MovePlateSpawn(x,y,false, null,Drill);
            x += xIncrement;
            y += yIncrement;
        }

        if(con.PositionOnBoard(x,y) && con.GetPosition(x,y).GetComponent<Chesssman>().player != player)
        {
            MovePlateAttackSpawn(x, y,false,null, Drill);
        }
    }
    

    public void LMovePlate()
    {
        PointMovePlate(xBoard + 1, yBoard + 2);
        PointMovePlate(xBoard + 1, yBoard - 2);
        PointMovePlate(xBoard - 1, yBoard + 2);
        PointMovePlate(xBoard - 1, yBoard - 2);
        PointMovePlate(xBoard + 2, yBoard + 1);
        PointMovePlate(xBoard + 2, yBoard - 1);
        PointMovePlate(xBoard - 2, yBoard + 1);
        PointMovePlate(xBoard - 2, yBoard - 1);

    }

    public bool canCastleRight = true;
    public bool canCastleLeft = true;
    public void SurroundMovePlate(string color)
    {
        PointMovePlate(xBoard + 1, yBoard);
        PointMovePlate(xBoard - 1, yBoard);
        PointMovePlate(xBoard, yBoard - 1);
        PointMovePlate(xBoard, yBoard + 1);
        PointMovePlate(xBoard + 1, yBoard + 1);
        PointMovePlate(xBoard + 1, yBoard - 1);
        PointMovePlate(xBoard - 1, yBoard + 1);
        PointMovePlate(xBoard - 1, yBoard - 1);
        
        if (canCastle == true && mps.blackkingVirgin == true && trueBlackVirginity == true && color == "black" && (castle == "left" || castle == "right"))
        {
            Debug.Log("OMG!!!!!! ");
            if(castle == "left")
            {
                PointMovePlate(xBoard - 2, yBoard);
            }
            else if (castle == "right")
            {
                PointMovePlate(xBoard + 2, yBoard);
            }
            castle = "none";
        }
        if (canCastle == true &&  mps.whitekingVirgin == true && trueWhiteVirginity == true && color == "white" &&  (castle == "left" || castle == "right"))
        {
            Debug.Log("OMG!!!!!! ");
            if (castle == "left")
            {
                PointMovePlate(xBoard - 2, yBoard);
            }
            else if (castle == "right")
            {
                PointMovePlate(xBoard + 2, yBoard);
            }
            castle = "none";
        }

    }

    public void PointMovePlate(int x, int y)
    {
        Controller con = controller.GetComponent<Controller>();

        if(con.PositionOnBoard(x,y))
        {
            GameObject piece = con.GetPosition(x,y);

            if( piece == null )
            {
                MovePlateSpawn(x,y, false,null,Drill);
            }
            else if (piece.GetComponent<Chesssman>().player != player )
            {
                MovePlateAttackSpawn(x, y,false,null,Drill);
            }

        }
    }

    public void PawnMovePlate(int x, int y,string name,bool doubleMove , bool promotion)
    {
        Controller con = controller.GetComponent<Controller>();

        if (con.PositionOnBoard(x, y))
        {
            GameObject piece = con.GetPosition(x, y);

            if (piece == null)
            {
                MovePlateSpawn(x, y,promotion,name,Drill);
            }

            if (con.PositionOnBoard(x + 1, y) && con.GetPosition(x + 1, y) != null && con.GetPosition(x + 1, y).GetComponent<Chesssman>().player != player && !doubleMove)
            {
                MovePlateAttackSpawn(x + 1, y, promotion,name,Drill); 
            }

            if (con.PositionOnBoard(x - 1, y) && con.GetPosition(x - 1, y) != null && con.GetPosition(x - 1, y).GetComponent<Chesssman>().player != player && !doubleMove)
            {
                MovePlateAttackSpawn(x - 1, y, promotion,name,Drill); 
            }

        }
    }

    
    

    public void MovePlateSpawn(int matrixX, int matrixY , bool promotion ,string name,bool drill)
    {
        if (drill)
        {
            float x = matrixX;
            float y = matrixY;

            x *= 0.66f;
            y *= 0.66f;

            x += -2.3f;
            y += -2.3f;

            shit.Drilling(x, y);

        }
        else
        {
            float x = matrixX;
            float y = matrixY;

            x *= 0.66f;
            y *= 0.66f;

            x += -2.3f;
            y += -2.3f;

            mp = Instantiate(movePlate, new Vector3(x, y, -3.0f), Quaternion.identity);
            MovePlate mpScript = mp.GetComponent<MovePlate>();
            mpScript.SetReference(gameObject);
            mpScript.SetCoords(matrixX, matrixY);

        }

        Drill = false;
    }

    public void MovePlateAttackSpawn(int matrixX, int matrixY, bool promotion,string name,bool drill)
    {

        if (drill)
        {

        }
        else
        {
            float x = matrixX;
            float y = matrixY;

            x *= 0.66f;
            y *= 0.66f;

            x += -2.3f;
            y += -2.3f;


            mp = Instantiate(movePlate, new Vector3(x, y, -3.0f), Quaternion.identity);

            MovePlate mpScript = mp.GetComponent<MovePlate>();
            mpScript.attack = true;
            mpScript.SetReference(gameObject);
            mpScript.SetCoords(matrixX, matrixY);
        }

        Drill = false;


    }



}
