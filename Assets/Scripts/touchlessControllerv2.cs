using System.Collections;
using System.Collections.Generic;
using System.IO.Ports;
using UnityEngine;

public class touchlessControllerv2 : MonoBehaviour {

    SerialPort sp = new SerialPort("COM3", 115200);

    string arduinoLine;
    string[] dataSplit;
    string xArduinoLine;
    string zArduinoLine;
    int xCoordinate;
    int zCoordinate;
    int xCoordinateSaved;
    int zCoordinateSaved;

    public int speed;
    //public int buffer;
    //int speed3;
    //int speed2;

    void Start () {
        //Arduino data init x----------------------------------------------------------------------------------------------------
        sp.Open();
        //sp.ReadTimeout = 1;

        InvokeRepeating("saveCoordinate", .06f, 1);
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

        print("X is " + xCoordinate);
        print("Z is " + zCoordinate);

        //Paddle movement -------------------------------------------------------------------------------------------------------

        //if (Mathf.Abs(zCoordinateSaved - zCoordinate) > 11)
        //{
            Vector3 pos = transform.position;

            if (zCoordinate > zCoordinateSaved && transform.position.z < 17)
            {
                pos.z += speed * Time.deltaTime;
            }
            if (zCoordinate < zCoordinateSaved && transform.position.z > 3)
            {
                pos.z -= speed * Time.deltaTime;
            }

            //transform.position = pos;
       // }

        //if (Mathf.Abs(xCoordinateSaved - xCoordinate) > 11)
        //{
            //Vector3 pos = transform.position;

            if (xCoordinate > xCoordinateSaved && transform.position.x < 17)
            {
                pos.x += speed * Time.deltaTime;
            }
            if (xCoordinate < xCoordinateSaved && transform.position.x > 3)
            {
                pos.x -= speed * Time.deltaTime;
            }

            transform.position = pos;
        //}
    }

    void saveCoordinate () {

        zCoordinateSaved = zCoordinate;
        xCoordinateSaved = xCoordinate;

        print("X Saved " + xCoordinateSaved);
        print("Z Saved " + zCoordinateSaved);
    }

    /*void pinballAcceleration () {

        speed3 = Mathf.Abs(zCoordinateSaved - zCoordinate);
        speed2 = Mathf.Abs(xCoordinateSaved - xCoordinate);
        print("Speed 2 = " + speed2);
        print("Speed 3 = " + speed3);
    }*/
} 