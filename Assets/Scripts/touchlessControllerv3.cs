using System.Collections;
using System.Collections.Generic;
using System.IO.Ports;
using UnityEngine;

public class touchlessControllerv3 : MonoBehaviour {

    SerialPort sp = new SerialPort("COM3", 115200);

    string arduinoLine;
    string[] dataSplit;
    string xArduinoLine;
    string zArduinoLine;
    int xCoordinate;
    int zCoordinate;
    int xCoordinateFar;
    int zCoordinateFar;
    int xCoordinateNear;
    int zCoordinateNear;
    int xCurrent;
    int zCurrent;
    int xSaved;
    int zSaved;
    private int flag = 1;

    public int speed;
    //public int buffer;
    //int speed3;
    //int speed2;

    void Start () {
        //Arduino data init x----------------------------------------------------------------------------------------------------
        sp.Open();
        //sp.ReadTimeout = 1;
        

        InvokeRepeating("saveCoordinate", .07f, .07f);
        
        //InvokeRepeating("pinballAcceleration", 1, 1);
    }

	void Update () {

        //Arduino data ---------------------------------------------------------------------------------------------------------
        arduinoLine = sp.ReadLine();
        dataSplit = arduinoLine.Split(" "[0]);

        for (int i = 0; i < dataSplit.Length; i++)
        {
            if (dataSplit[0] == "a")
            {
                xArduinoLine = dataSplit[1];
                xCoordinate = int.Parse(xArduinoLine);
                
            }
            else if (dataSplit[0] == "b")
            {
                zArduinoLine = dataSplit[1];
                zCoordinate = int.Parse(zArduinoLine);
                
            }
            else
            {
                print("No Data Split");
            }
        }

        //print("X is " + xCoordinate);
        //print("Z is " + zCoordinate);

        //Calibration -------------------------------------------------------------------------------------------------------

        if (flag == 1 && Input.GetKeyUp(KeyCode.Space))
        {
            xCoordinateFar = xCoordinate;
            zCoordinateFar = zCoordinate;
            print("X Far is " + xCoordinate);
            print("Z Far is " + zCoordinate);
            flag = 2;
        }

        else if (flag == 2 && Input.GetKeyUp(KeyCode.Space))
        {
            xCoordinateNear = xCoordinate;
            zCoordinateNear = zCoordinate;
            print("X Near is " + xCoordinate);
            print("Z Near is " + zCoordinate);
            flag = 3;
        }

        //Paddle movement -------------------------------------------------------------------------------------------------------
        else if (flag == 3)
        {

            zCurrent = zCoordinateNear - zCoordinate;
            xCurrent = xCoordinateNear - xCoordinate;

            //print("Z " + zCurrent);
            //print("X " + xCurrent);

            Vector3 pos = transform.position;

            if (zCurrent < zSaved && transform.position.z < 17)
            {
                pos.z += speed * Time.deltaTime;
            }
            if (zCurrent > zSaved && transform.position.z > 3)
            {
                pos.z -= speed * Time.deltaTime;
            }
            if (xCurrent < xSaved && transform.position.x < 17)
            {
                pos.x += speed * Time.deltaTime;
            }
            if (xCurrent > xSaved && transform.position.x > 3)
            {
                pos.x -= speed * Time.deltaTime;
            }

            transform.position = pos;
        }
    }

    void saveCoordinate () {

        zSaved = zCurrent;
        xSaved = xCurrent;

        //print("X Saved " + xSaved);
        //print("Z Saved " + zSaved);
    }

    /*void pinballAcceleration () {

        speed3 = Mathf.Abs(zCoordinateSaved - zCoordinate);
        speed2 = Mathf.Abs(xCoordinateSaved - xCoordinate);
        print("Speed 2 = " + speed2);
        print("Speed 3 = " + speed3);
    }*/
} 