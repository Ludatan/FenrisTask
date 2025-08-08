using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class GolfClubMover : MonoBehaviour
{
    // This script needs to be attached to the GolfClubMover GameObject
    public TextAsset jsonFile; // Contains the data points and critical events
    int critical1 = -1; // P1
    int critical2 = -1; // P7
    int critical3 = -1; // P10
    float oldSliderValue = -1.0f;
    float zoom = 2.0f; // Makes data points positions better visible
    List<DataPoint> dataPoints;
    Transform GolfClub = null; // The entire golf club model
    Transform ClubRotation = null; // Used for aligning the golf club head
    Transform GolfHead = null; // The head of the golf club model
    Transform StartPoint = null; // Green data point
    Transform MidPoint = null; // Red data point
    Transform ShaftPoint = null; // Blue data point
    Transform HeadPoint = null; // Yellow data point
    bool ready = false; // Is set when initialization finished correctly
    Slider mainSlider = null; // Used to control the movement of the golf club

    void ReadDataPoint(JsonTextReader reader)
    {
        string lastPropertyName="";
        Vector3 v3 = Vector3.zero;
        DataPoint dp = new DataPoint();
        while (reader.Read())
        {
            if (reader.Value != null)
            {
                string stringValue = reader.Value.ToString();
                string stringToken = reader.TokenType.ToString();
                float floatValue = 0;
                if (stringToken.Equals("PropertyName")) {
                    lastPropertyName = stringValue;
                    v3 = new Vector3(float.MinValue,float.MinValue,float.MinValue);
                }
                if (stringToken.Equals("Float")) {
                    if (float.TryParse(stringValue,out floatValue) && v3.x==float.MinValue) v3.x=floatValue;
                    else if (float.TryParse(stringValue,out floatValue) && v3.y==float.MinValue) v3.y=floatValue;
                    else if (float.TryParse(stringValue,out floatValue) && v3.z==float.MinValue) { 
                        v3.z = floatValue;
                        //Debug.Log(lastPropertyName+":"+stringValue+"=="+floatValue);
                        if (lastPropertyName.Equals("start")) dp.start = v3;
                        if (lastPropertyName.Equals("mid")) dp.mid = v3;
                        if (lastPropertyName.Equals("end")) dp.end = v3;
                        if (lastPropertyName.Equals("shaft")) { dp.shaft = v3; dataPoints.Add(dp); return; }  // done reading this dp
                    }
                }
            }
        }
    }

    void ReadCriticalEvents(JsonTextReader reader)
    {
        while (reader.Read())
        {
            if (reader.Value != null)
            {
                string stringValue = reader.Value.ToString();
                string stringToken = reader.TokenType.ToString();
                int intValue = -1;
                if (stringToken.Equals("Integer")) {
                    if (Int32.TryParse(stringValue,out intValue) && critical1<0) critical1 = intValue;
                    else if (Int32.TryParse(stringValue,out intValue) && critical2<0) critical2 = intValue;
                    else if (Int32.TryParse(stringValue,out intValue) && critical3<0) { critical3 = intValue; return; }
                }
            }
        }
    }

    void ReadJSon() 
    {
        critical1 = -1; critical2 = -1; critical3 = -1;
        dataPoints=new List<DataPoint>();
        JsonTextReader reader = new JsonTextReader(new StringReader(jsonFile.text));
        while (reader.Read())
        {
            if (reader.Value != null)
            {
                int intValue = -1;
                string stringValue = reader.Value.ToString();
                string stringToken = reader.TokenType.ToString();
                if (stringValue.Equals("critical_events")) ReadCriticalEvents(reader);
                else if (critical3<0) continue; // wait for critical events 
                if (stringToken.Equals("PropertyName") && Int32.TryParse(stringValue,out intValue))
                {
                    // We are only interested in the data points between P1 and P7
                    if (intValue >= critical1 && intValue <= critical2) ReadDataPoint(reader);
                }
                //else Debug.Log("Token,Value:"+ reader.TokenType+","+reader.Value);
            }
        }
    }

    void Start()
    {
        ReadJSon();
        /*for(int i = 0; i < dataPoints.Count; i++){
            Debug.Log(i+"::"+dataPoints[i].start+" "+dataPoints[i].mid+" "+dataPoints[i].end+" "+dataPoints[i].shaft);
        }*/
        GameObject GC = GameObject.Find("GolfClub");
        if (GC != null)
        {
            GolfClub = GC.transform;
            if (GolfClub != null) ClubRotation = GolfClub.Find("ClubRotation");
            if (ClubRotation != null) GolfHead = ClubRotation.Find("End");
        }
        else Debug.Log("GolfClubMover is unable to find the GolfClub GameObject in scene");

        // These points are attached to the GolfClubMover on which this script is attached
        StartPoint = transform.Find("StartGreen");
        MidPoint = transform.Find("MidRed");
        ShaftPoint = transform.Find("ShaftBlue");
        HeadPoint = transform.Find("HeadYellow");

        GameObject SGO = GameObject.Find("Slider");
        if (SGO != null)
        {
            mainSlider = SGO.GetComponent<Slider>();
            if (mainSlider != null)
            {
                mainSlider.minValue = 1;
                mainSlider.maxValue = critical2 - critical1;
                mainSlider.value = 1;
            }
        }
        else Debug.Log("GolfClubMover is unable to find the Slider GameObject in scene");

        if (dataPoints.Count > 0 && StartPoint != null && MidPoint != null && ShaftPoint != null && HeadPoint != null && mainSlider != null && GolfHead != null) { ready = true; Debug.Log("GolfClubMover is ready to go!"); }
        else Debug.Log("GolfClubMover encountered a problem during initialization"); // Could have thrown an error but this is fine for the task at hand
    }

    void Update()
    {
        if (ready)
        {
            if (oldSliderValue != mainSlider.value)
            {
                oldSliderValue = mainSlider.value;

                // Reposition the colored reference points
                StartPoint.position = dataPoints[(int)mainSlider.value].start * zoom;
                MidPoint.position = dataPoints[(int)mainSlider.value].mid * zoom;
                HeadPoint.position = dataPoints[(int)mainSlider.value].end * zoom;
                ShaftPoint.position = dataPoints[(int)mainSlider.value].shaft * zoom;

                // Align Golfclub swing correctly
                GolfClub.position = MidPoint.position;
                ClubRotation.localRotation = Quaternion.identity;
                Vector3 MidToStart = StartPoint.position - MidPoint.position;
                Vector3 MidToShaft = ShaftPoint.position - MidPoint.position;
                Vector3 LookTarget = ((MidToStart + (-1.0f * MidToShaft)) * 0.5f) + MidPoint.position;
                GolfClub.LookAt(LookTarget);

                // Rotate Golfclub so it aligns the head correctly
                Vector3 v1 = HeadPoint.position - ShaftPoint.position;
                Vector3 v2 = GolfHead.position - ClubRotation.position;
                ClubRotation.localEulerAngles = new Vector3(0.0f, 0.0f, Vector3.Angle(v1, v2));
            }
        }
    }
}