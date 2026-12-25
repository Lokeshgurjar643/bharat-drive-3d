using System;
using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.Core
{
    public enum VehicleCategory
    {
        Car,
        TwoWheeler,
        ThreeWheeler,
        Heavy,
        Emergency
    }

    public enum DistrictId
    {
        PinkCity,
        MIRoad,
        Residential,
        Highway,
        Industrial,
        Rural
    }

    public enum CameraViewMode
    {
        ThirdPersonChase,
        CloseChase,
        Hood,
        CockpitFPV,
        Overhead
    }

    public enum WeatherPreset
    {
        Clear,
        Rain,
        Fog
    }

    public enum TimeOfDayPreset
    {
        Dawn,
        Day,
        Sunset,
        Night,
        Cycle
    }

    public enum GraphicsPreset
    {
        Low,
        Medium,
        High,
        Ultra
    }

    public enum TrafficDensity
    {
        Low,
        Medium,
        High
    }

    public enum SignalPhase
    {
        NorthSouthGreen,
        NorthSouthYellow,
        EastWestGreen,
        EastWestYellow
    }

    public enum TrafficAIState
    {
        Idle,
        Driving,
        Following,
        Braking,
        Stopped,
        Turning,
        Overtaking,
        Yielding,
        EmergencyResponse
    }

    public enum GameFlowState
    {
        MainMenu,
        Playing,
        Paused,
        Garage
    }

    public enum GameModeType
    {
        FreeRoam,
        Career,
        Challenge
    }

    [Serializable]
    public class VehicleSpec
    {
        public string id;
        public string displayName;
        public VehicleCategory category;
        public string description;
        public int price;
        public float massKg;
        public float maxSpeedKmh;
        public float reverseSpeedKmh;
        public float motorTorque;
        public float brakeTorque;
        public float maxSteerAngle;
        public float wheelRadius;
        public float length;
        public float width;
        public float height;
        public bool isTwoWheeler;
        public bool isEmergency;
        public float fuelCapacityLiters;
        public float fuelBurnPerMeter;
        public Color bodyColor;
        public Vector3 chaseOffset;
        public Vector3 cockpitOffset;
        public float baseEnginePitch;
    }

    [Serializable]
    public class VehicleCustomizationData
    {
        public string vehicleId;
        public string hexColor;
        public string plateText = "RJ14 BD 2026";
        public int wheelStyle;
        public int engineLevel;
        public int brakeLevel;
        public int suspensionLevel;
    }

    [Serializable]
    public class MissionStepData
    {
        public Vector3 position;
        public float radius;
        public string label;
        public bool requireStop;
    }

    [Serializable]
    public class MissionData
    {
        public string id;
        public string title;
        public string missionType;
        public string description;
        public string recommendedVehicleId;
        public int rewardRupees;
        public int rewardXp;
        public float timeLimitSec;
        public List<MissionStepData> steps = new();
    }
}
