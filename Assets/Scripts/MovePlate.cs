using UnityEngine;

public class MovePlate : MonoBehaviour
{
    public GameObject controller;
    public GameObject[] promotedPiece;

    public GameObject chesspiece;
    public GameObject tried;

    public Controller shit;
    public Chesssman cm;

    GameObject reference = null;

    //Board positions
    int matrixX;
    int matrixY;

    //false: movement, true :attacking
    public bool attack = false;
    public bool promote = false;

    public bool whiteLrookVirgin = true;
    public bool whiteRrookVirgin = true;
    public bool whitekingVirgin = true;
    public bool blackkingVirgin = true;
    public bool blackLrookVirgin = true;
    public bool blackRrookVirgin = true;

    public bool isSomeonebw;

    public bool whiteVirgin = true;
    public bool blackVirgin = true;

    public bool trueVirginity = false;


    int x1, x2, y1, y2; 

    private void Start()
    {
        shit = GameObject.FindGameObjectWithTag("GameController").GetComponent<Controller>();
        cm = GameObject.FindGameObjectWithTag("chessman").GetComponent<Chesssman>();
        if (promote)
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.red;
        }

        if (attack)
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.blue;
        }
        
        promotedPiece = new GameObject[16];
        //chesspiece.GetComponent<SpriteRenderer>().sprite = white_QQueen;

    }

    
    public void OnMouseUp()
    {
        controller = GameObject.FindGameObjectWithTag("GameController");
        if(attack)
        {
            GameObject cp = controller.GetComponent<Controller>().GetPosition(matrixX,matrixY);
            Debug.Log(cp.name);
            if (cp.name == "white_king")
            {
                Debug.Log("cp.name :"+ cp.name);
                controller.GetComponent<Controller>().Winner("black");
            }
            else if (cp.name == "black_king")
            {
                Debug.Log("cp.name :" + cp.name);
                controller.GetComponent<Controller>().Winner("white");
            }

            Destroy(cp);

        }

        if(controller != null)
        {
            controller.GetComponent<Controller>().SetPositionEmpty(reference.GetComponent<Chesssman>().GetXBoard(), reference.GetComponent<Chesssman>().GetYBoard());
        }
        else
        {
            Debug.Log("Controller is null");
        }
        /*
        //kings virginity
        if(reference.name == "white_king" && whitekingVirgin == true )
        {
            if(whiteLrookVirgin == true)
            {
                Debug.Log("2");
                //cm = GameObject.FindGameObjectWithTag("chessman").GetComponent<Chesssman>();
                x1 = 4;  y1 = 0;  x2 = 0;  y2 = 0;
                isSomeonebw = shit.CheckObjectsBetweenPoints(x1,y1,x2,y2,"black", "L");
                if(!isSomeonebw)
                {
                    trueVirginity = true;
                }
            }
            if(whiteRrookVirgin == true)
            {
                Debug.Log("2");
                //cm = GameObject.FindGameObjectWithTag("chessman").GetComponent<Chesssman>();
                x1 = 4;  y1 = 0;  x2 = 7;  y2 = 0;
                isSomeonebw = shit.CheckObjectsBetweenPoints(x1, y1, x2, y2, "black", "R");
                if (!isSomeonebw)
                {
                    trueVirginity = true;
                }
            }
        }

        if (reference.name == "black_king" && blackkingVirgin == true)
        {
            if (blackLrookVirgin == true)
            {
                Debug.Log("2");
                //cm = GameObject.FindGameObjectWithTag("chessman").GetComponent<Chesssman>();
                x1 = 4;  y1 = 7;  x2 = 0;  y2 = 7;
                isSomeonebw = shit.CheckObjectsBetweenPoints(x1, y1, x2, y2, "black", "L");
                if (!isSomeonebw)
                {
                    trueVirginity = true;
                }
            }
            if (blackRrookVirgin == true)
            {
                Debug.Log("2");
                //cm = GameObject.FindGameObjectWithTag("chessman").GetComponent<Chesssman>();
                x1 = 4;  y1 = 7;  x2 = 7; y2 = 7;
                isSomeonebw = shit.CheckObjectsBetweenPoints(x1, y1, x2, y2, "black", "L");
                if (!isSomeonebw)
                {
                    trueVirginity = true;
                }
            }
        }
        */

        //promotion instantiation
        if ((reference.name == "white_pawn1" || reference.name == "white_pawn2" || reference.name == "white_pawn3" || reference.name == "white_pawn4" || reference.name == "white_pawn5" || reference.name == "white_pawn6" || reference.name == "white_pawn7" || reference.name == "white_pawn8") && reference.GetComponent<Chesssman>().GetYBoard() == 6)
        {
            reference.GetComponent<Chesssman>().SetXBoard(matrixX);
            reference.GetComponent<Chesssman>().SetYBoard(matrixY);
            reference.GetComponent<Chesssman>().SetCoords();

            shit.GetComponent<Controller>().PromotionPiece("white_pawn", reference.GetComponent<Chesssman>().GetXBoard(),reference.GetComponent<Chesssman>().GetYBoard());
            Destroy(reference);
        }
        
        else if((reference.name == "black_pawn1"|| reference.name == "black_pawn2" || reference.name == "black_pawn3" || reference.name == "black_pawn4" || reference.name == "black_pawn5" || reference.name == "black_pawn6" || reference.name == "black_pawn7" || reference.name == "black_pawn8" )&& reference.GetComponent<Chesssman>().GetYBoard() == 1)
        {
            reference.GetComponent<Chesssman>().SetXBoard(matrixX);
            reference.GetComponent<Chesssman>().SetYBoard(matrixY);
            reference.GetComponent<Chesssman>().SetCoords();

            shit.GetComponent<Controller>().PromotionPiece("black_pawn", reference.GetComponent<Chesssman>().GetXBoard(), reference.GetComponent<Chesssman>().GetYBoard());
            Destroy(reference);
        }

        reference.GetComponent<Chesssman>().SetXBoard(matrixX);
        reference.GetComponent<Chesssman>().SetYBoard(matrixY);
        reference.GetComponent<Chesssman>().SetCoords();

        if (reference.name == "white_king" && whiteVirgin == true )
        {
            whiteVirgin = false;
            cm.trueWhiteVirginity = false;
        }
        else if(reference.name == "white_rookL" && whiteLrookVirgin == true )
        {
            whiteLrookVirgin = false;
            cm.canCastleLeft = false;
            Debug.Log("cannot castle left" + whiteLrookVirgin);
        }
        else if(reference.name == "white_rookR" && whiteRrookVirgin==true )
        {
            whiteRrookVirgin = false;
            cm.canCastleRight = false;
            Debug.Log("cannot castle right" + whiteRrookVirgin);

        }


        else if (reference.name == "black_king" && blackVirgin == true)
        {
            blackVirgin = false;
            cm.trueBlackVirginity = false;
        }
        else if (reference.name == "black_rookL" && blackLrookVirgin == true)
        {
            blackLrookVirgin = false;
        }
        else if (reference.name == "black_rookR" && blackRrookVirgin == true)
        {
            blackRrookVirgin = false;
        }

        controller.GetComponent<Controller>().NextTurn();
        controller.GetComponent<Controller>().SetPosition(reference);

        reference.GetComponent<Chesssman>().DestryMoveMovePlate();
       
    }

    public void SetCoords(int x,int y)
    {
        matrixX = x;
        matrixY = y;
    }


    public void SetReference(GameObject obj)
    {
        reference = obj;
    }

    public GameObject GetReference()
    {
        return reference;
    }

    

}



