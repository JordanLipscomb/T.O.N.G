using System.Collections;
using System.Collections.Generic;
using System.IO.Ports;
using UnityEngine;

public class touchlessController : MonoBehaviour {

    SerialPort sp = new SerialPort("COM3", 115200);

    private string arduinoLine;
    private string[] dataSplit;
    private string xArduinoLine;
    private string zArduinoLine;
    private int xCoordinate;
    private int zCoordinate;
    private int xCoordinateSaved;
    private int zCoordinateSaved;

    public float speed;

    // Use this for initialization
    void Start () {

        sp.Open();
        //sp.ReadTimeout = 1;

        for (int i = 0; i < 2; i++)
        {
            arduinoLine = sp.ReadLine();
            dataSplit = arduinoLine.Split(" "[0]);

            if (dataSplit[0] == "a")
            {
                xArduinoLine = dataSplit[1];
            }
            else if (dataSplit[0] == "b")
            {
                zArduinoLine = dataSplit[1];
            }
        }

        xCoordinate = int.Parse(xArduinoLine);
        zCoordinate = int.Parse(zArduinoLine);

        xCoordinateSaved = xCoordinate;
        zCoordinateSaved = zCoordinate;

        print("X Start is " + xCoordinateSaved);
        print("Z Start is " + zCoordinateSaved);

    }
	
	// Update is called once per frame
	void Update () {

        //Arduino data ---------------------------------------------------------------------------------------------------------

        arduinoLine = sp.ReadLine();
        dataSplit = arduinoLine.Split(" "[0]);

        for (int i = 0; i < dataSplit.Length; i++)
        {
            if (dataSplit[0] == "a")
            {
                xArduinoLine = dataSplit[1];
            }
            else if (dataSplit[0] == "b")
            {
                zArduinoLine = dataSplit[1];
            }
        }

        xCoordinate = int.Parse(xArduinoLine);
        zCoordinate = int.Parse(zArduinoLine);

        print("X is " + xCoordinate);
        print("Z is " + zCoordinate);

        //Paddle movement -------------------------------------------------------------------------------------------------------

        Vector3 pos = transform.position;

        if (zCoordinate > zCoordinateSaved && transform.position.z <= 18)
        {
            pos.z += speed * Time.deltaTime;
            zCoordinateSaved = zCoordinate;
        }
        if (zCoordinate < zCoordinateSaved && transform.position.z >= -2)
        {
            pos.z -= speed * Time.deltaTime;
            zCoordinateSaved = zCoordinate;
        }
        if (xCoordinate > xCoordinateSaved && transform.position.x <= 18)
        {
            pos.x += speed * Time.deltaTime;
            xCoordinateSaved = xCoordinate;
        }
        if (xCoordinate < xCoordinateSaved && transform.position.x >= -2)
        {
            pos.x -= speed * Time.deltaTime;
            xCoordinateSaved = xCoordinate;
        }

        transform.position = pos;

    }
}
