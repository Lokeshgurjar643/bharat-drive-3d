using System.Collections.Generic;
using UnityEngine;

namespace BharatDrive.Core
{
    /// <summary>
    /// Central catalog of all 16 Jaipur Indian vehicles and 7 starter career missions.
    /// Proportions and handling mirror the shared web catalog so both editions feel consistent.
    /// </summary>
    public static class VehicleCatalog
    {
        public static readonly string[] StarterVehicles = { "hatchback", "scooter", "motorcycle", "auto" };
        public static readonly int[] UpgradeCosts = { 0, 4500, 9500, 16500 };
        public const int RepairCost = 500;
        public const int MaxUpgradeLevel = 3;

        public static readonly List<VehicleSpec> Vehicles = new()
        {
            new VehicleSpec { id = "hatchback", displayName = "Jaipur Swift Hatchback", category = VehicleCategory.Car, description = "Agile city hatchback ideal for narrow Pink City lanes.", price = 0, massKg = 980, maxSpeedKmh = 142, reverseSpeedKmh = 28, motorTorque = 1050, brakeTorque = 2800, maxSteerAngle = 32, wheelRadius = 0.31f, length = 3.85f, width = 1.74f, height = 1.50f, fuelCapacityLiters = 40, fuelBurnPerMeter = 0.0008f, bodyColor = new Color(0.82f, 0.18f, 0.18f), chaseOffset = new Vector3(0, 2.7f, -6.5f), cockpitOffset = new Vector3(-0.36f, 1.15f, 0.25f), baseEnginePitch = 0.95f },
            new VehicleSpec { id = "sedan", displayName = "Rajputana Sedan", category = VehicleCategory.Car, description = "Balanced urban & highway cruiser.", price = 18000, massKg = 1220, maxSpeedKmh = 158, reverseSpeedKmh = 30, motorTorque = 1320, brakeTorque = 3200, maxSteerAngle = 30, wheelRadius = 0.33f, length = 4.32f, width = 1.78f, height = 1.46f, fuelCapacityLiters = 48, fuelBurnPerMeter = 0.0009f, bodyColor = new Color(0.91f, 0.93f, 0.95f), chaseOffset = new Vector3(0, 2.85f, -7.0f), cockpitOffset = new Vector3(-0.38f, 1.14f, 0.28f), baseEnginePitch = 0.9f },
            new VehicleSpec { id = "luxury_sedan", displayName = "Maharaja Executive", category = VehicleCategory.Car, description = "Refined executive sedan with plush suspension.", price = 48000, massKg = 1580, maxSpeedKmh = 180, reverseSpeedKmh = 32, motorTorque = 1850, brakeTorque = 3800, maxSteerAngle = 29, wheelRadius = 0.35f, length = 4.82f, width = 1.88f, height = 1.42f, fuelCapacityLiters = 62, fuelBurnPerMeter = 0.0012f, bodyColor = new Color(0.14f, 0.18f, 0.26f), chaseOffset = new Vector3(0, 3.0f, -7.8f), cockpitOffset = new Vector3(-0.40f, 1.16f, 0.30f), baseEnginePitch = 0.85f },
            new VehicleSpec { id = "suv", displayName = "Aravalli Thar 4x4 SUV", category = VehicleCategory.Car, description = "High-clearance 4x4 SUV with matte hardtop & rear spare.", price = 28000, massKg = 1780, maxSpeedKmh = 150, reverseSpeedKmh = 28, motorTorque = 1950, brakeTorque = 3600, maxSteerAngle = 29, wheelRadius = 0.40f, length = 4.45f, width = 1.90f, height = 1.82f, fuelCapacityLiters = 65, fuelBurnPerMeter = 0.0013f, bodyColor = new Color(0.56f, 0.11f, 0.10f), chaseOffset = new Vector3(0, 3.2f, -7.4f), cockpitOffset = new Vector3(-0.42f, 1.44f, 0.25f), baseEnginePitch = 0.72f },
            new VehicleSpec { id = "sports", displayName = "Jaipur GT Sports", category = VehicleCategory.Car, description = "Sharp NH-48 expressway coupe.", price = 65000, massKg = 1320, maxSpeedKmh = 215, reverseSpeedKmh = 36, motorTorque = 3800, brakeTorque = 4600, maxSteerAngle = 31, wheelRadius = 0.34f, length = 4.44f, width = 1.96f, height = 1.24f, fuelCapacityLiters = 58, fuelBurnPerMeter = 0.0016f, bodyColor = new Color(0.88f, 0.11f, 0.28f), chaseOffset = new Vector3(0, 2.5f, -7.0f), cockpitOffset = new Vector3(-0.34f, 1.0f, 0.15f), baseEnginePitch = 1.15f },
            new VehicleSpec { id = "supercar", displayName = "Rajasthani V10 Hyper", category = VehicleCategory.Car, description = "Track-bred flagship hypercar.", price = 140000, massKg = 1390, maxSpeedKmh = 260, reverseSpeedKmh = 38, motorTorque = 4800, brakeTorque = 5500, maxSteerAngle = 30, wheelRadius = 0.35f, length = 4.62f, width = 2.04f, height = 1.16f, fuelCapacityLiters = 70, fuelBurnPerMeter = 0.0021f, bodyColor = new Color(0.96f, 0.62f, 0.04f), chaseOffset = new Vector3(0, 2.4f, -7.2f), cockpitOffset = new Vector3(-0.35f, 0.96f, 0.2f), baseEnginePitch = 1.35f },
            new VehicleSpec { id = "motorcycle", displayName = "Classic 350 Motorcycle", category = VehicleCategory.TwoWheeler, description = "Agile cruiser motorcycle built for dense bazaars.", price = 0, massKg = 195, maxSpeedKmh = 122, reverseSpeedKmh = 10, motorTorque = 620, brakeTorque = 900, maxSteerAngle = 36, wheelRadius = 0.32f, length = 2.05f, width = 0.80f, height = 1.16f, isTwoWheeler = true, fuelCapacityLiters = 14, fuelBurnPerMeter = 0.0004f, bodyColor = new Color(0.72f, 0.11f, 0.11f), chaseOffset = new Vector3(0, 2.1f, -4.6f), cockpitOffset = new Vector3(0, 1.28f, 0.22f), baseEnginePitch = 1.25f },
            new VehicleSpec { id = "scooter", displayName = "Pastel Retro Scooter", category = VehicleCategory.TwoWheeler, description = "Easy city commuter with tight turning radius.", price = 0, massKg = 112, maxSpeedKmh = 78, reverseSpeedKmh = 8, motorTorque = 360, brakeTorque = 620, maxSteerAngle = 38, wheelRadius = 0.21f, length = 1.72f, width = 0.72f, height = 1.08f, isTwoWheeler = true, fuelCapacityLiters = 7, fuelBurnPerMeter = 0.0003f, bodyColor = new Color(0.61f, 0.78f, 0.91f), chaseOffset = new Vector3(0, 2.0f, -4.2f), cockpitOffset = new Vector3(0, 1.24f, 0.18f), baseEnginePitch = 1.45f },
            new VehicleSpec { id = "auto", displayName = "Pink City Auto-Rickshaw", category = VehicleCategory.ThreeWheeler, description = "Iconic green & yellow canopy three-wheeler.", price = 0, massKg = 420, maxSpeedKmh = 64, reverseSpeedKmh = 16, motorTorque = 760, brakeTorque = 1200, maxSteerAngle = 38, wheelRadius = 0.22f, length = 2.55f, width = 1.36f, height = 1.74f, fuelCapacityLiters = 12, fuelBurnPerMeter = 0.0006f, bodyColor = new Color(0.11f, 0.54f, 0.29f), chaseOffset = new Vector3(0, 2.7f, -5.6f), cockpitOffset = new Vector3(0, 1.36f, 0.34f), baseEnginePitch = 1.15f },
            new VehicleSpec { id = "pickup", displayName = "Rajasthani Pickup", category = VehicleCategory.Heavy, description = "Utility cargo pickup for rural & bazaar deliveries.", price = 22000, massKg = 2150, maxSpeedKmh = 118, reverseSpeedKmh = 24, motorTorque = 3100, brakeTorque = 4100, maxSteerAngle = 28, wheelRadius = 0.38f, length = 4.90f, width = 1.92f, height = 1.72f, fuelCapacityLiters = 70, fuelBurnPerMeter = 0.0014f, bodyColor = new Color(0.85f, 0.47f, 0.02f), chaseOffset = new Vector3(0, 3.6f, -8.8f), cockpitOffset = new Vector3(-0.42f, 1.44f, 0.90f), baseEnginePitch = 0.68f },
            new VehicleSpec { id = "truck", displayName = "Highway Truck (Sadak Ka Raja)", category = VehicleCategory.Heavy, description = "Decorated folk-art cargo hauler for NH-48.", price = 34000, massKg = 11200, maxSpeedKmh = 78, reverseSpeedKmh = 14, motorTorque = 9500, brakeTorque = 15000, maxSteerAngle = 24, wheelRadius = 0.52f, length = 7.80f, width = 2.48f, height = 3.10f, fuelCapacityLiters = 220, fuelBurnPerMeter = 0.0022f, bodyColor = new Color(0.92f, 0.59f, 0.32f), chaseOffset = new Vector3(0, 5.2f, -12.6f), cockpitOffset = new Vector3(-0.62f, 2.15f, 2.85f), baseEnginePitch = 0.52f },
            new VehicleSpec { id = "bus", displayName = "JCTSL City Bus", category = VehicleCategory.Heavy, description = "Municipal bus serving MI Road and the highway depot.", price = 38000, massKg = 9500, maxSpeedKmh = 82, reverseSpeedKmh = 16, motorTorque = 8600, brakeTorque = 13500, maxSteerAngle = 24, wheelRadius = 0.48f, length = 9.60f, width = 2.52f, height = 3.12f, fuelCapacityLiters = 180, fuelBurnPerMeter = 0.0021f, bodyColor = new Color(0.77f, 0.21f, 0.15f), chaseOffset = new Vector3(0, 5.6f, -14.2f), cockpitOffset = new Vector3(-0.68f, 2.24f, 3.80f), baseEnginePitch = 0.56f },
            new VehicleSpec { id = "coach", displayName = "RSRTC Express Coach", category = VehicleCategory.Heavy, description = "Long-distance Rajasthan highway tourist coach.", price = 52000, massKg = 11800, maxSpeedKmh = 108, reverseSpeedKmh = 18, motorTorque = 11200, brakeTorque = 16500, maxSteerAngle = 23, wheelRadius = 0.50f, length = 10.60f, width = 2.56f, height = 3.24f, fuelCapacityLiters = 260, fuelBurnPerMeter = 0.0024f, bodyColor = new Color(0.11f, 0.31f, 0.85f), chaseOffset = new Vector3(0, 6.0f, -15.5f), cockpitOffset = new Vector3(-0.70f, 2.36f, 4.25f), baseEnginePitch = 0.54f },
            new VehicleSpec { id = "tractor", displayName = "Kisan Field Tractor", category = VehicleCategory.Heavy, description = "High-torque farm tractor for Rural Outskirts.", price = 16000, massKg = 2800, maxSpeedKmh = 46, reverseSpeedKmh = 12, motorTorque = 3600, brakeTorque = 4800, maxSteerAngle = 32, wheelRadius = 0.62f, length = 3.15f, width = 1.88f, height = 2.05f, fuelCapacityLiters = 55, fuelBurnPerMeter = 0.0014f, bodyColor = new Color(0.79f, 0.16f, 0.16f), chaseOffset = new Vector3(0, 3.3f, -6.4f), cockpitOffset = new Vector3(0, 1.80f, -0.45f), baseEnginePitch = 0.48f },
            new VehicleSpec { id = "ambulance", displayName = "108 Emergency Ambulance", category = VehicleCategory.Emergency, description = "Activate siren [E] so nearby traffic yields.", price = 30000, massKg = 2650, maxSpeedKmh = 126, reverseSpeedKmh = 24, motorTorque = 3600, brakeTorque = 4800, maxSteerAngle = 28, wheelRadius = 0.36f, length = 5.20f, width = 2.08f, height = 2.48f, isEmergency = true, fuelCapacityLiters = 80, fuelBurnPerMeter = 0.0013f, bodyColor = new Color(0.96f, 0.97f, 0.98f), chaseOffset = new Vector3(0, 3.9f, -9.0f), cockpitOffset = new Vector3(-0.48f, 1.70f, 1.32f), baseEnginePitch = 0.80f },
            new VehicleSpec { id = "police_suv", displayName = "Jaipur Police Interceptor", category = VehicleCategory.Emergency, description = "Patrol SUV with flashing red/blue lightbar.", price = 42000, massKg = 1920, maxSpeedKmh = 158, reverseSpeedKmh = 32, motorTorque = 3300, brakeTorque = 4300, maxSteerAngle = 30, wheelRadius = 0.39f, length = 4.56f, width = 1.96f, height = 1.74f, isEmergency = true, fuelCapacityLiters = 68, fuelBurnPerMeter = 0.0013f, bodyColor = new Color(0.97f, 0.98f, 0.99f), chaseOffset = new Vector3(0, 3.5f, -8.0f), cockpitOffset = new Vector3(-0.42f, 1.44f, 0.25f), baseEnginePitch = 0.82f }
        };

        public static readonly List<MissionData> Missions = new()
        {
            new MissionData
            {
                id = "m_taxi_pink", title = "Pink City Auto Taxi", missionType = "taxi",
                description = "Pick up a tourist at MI Road Plaza and drop safely at Hawa Mahal.",
                recommendedVehicleId = "auto", rewardRupees = 3800, rewardXp = 240, timeLimitSec = 180,
                steps = new List<MissionStepData> {
                    new() { position = new Vector3(0, 0, 0), radius = 16, label = "Pickup: MI Road Plaza", requireStop = true },
                    new() { position = new Vector3(120, 0, -650), radius = 18, label = "Dropoff: Hawa Mahal", requireStop = true }
                }
            },
            new MissionData
            {
                id = "m_food_chai", title = "Johari Bazaar Delivery", missionType = "food_delivery",
                description = "Collect fresh snacks from Johari Bazaar and deliver to Vaishali Park.",
                recommendedVehicleId = "scooter", rewardRupees = 3200, rewardXp = 200, timeLimitSec = 240,
                steps = new List<MissionStepData> {
                    new() { position = new Vector3(-240, 0, -650), radius = 14, label = "Pickup: Johari Bazaar", requireStop = true },
                    new() { position = new Vector3(-1000, 0, 310), radius = 20, label = "Deliver: Vaishali Park", requireStop = true }
                }
            },
            new MissionData
            {
                id = "m_bus_jctsl", title = "JCTSL Route #14 Bus Service", missionType = "bus_route",
                description = "Serve MI Road, Tonk Bus Station, and the NH-48 corridor.",
                recommendedVehicleId = "bus", rewardRupees = 6000, rewardXp = 380, timeLimitSec = 320,
                steps = new List<MissionStepData> {
                    new() { position = new Vector3(0, 0, 0), radius = 18, label = "Stop 1: MI Road Central", requireStop = true },
                    new() { position = new Vector3(140, 0, 740), radius = 20, label = "Stop 2: Tonk Bus Station", requireStop = true },
                    new() { position = new Vector3(0, 0, 820), radius = 20, label = "Stop 3: Tonk Crossing", requireStop = true }
                }
            },
            new MissionData
            {
                id = "m_truck_cargo", title = "NH-48 Cargo Haul", missionType = "highway_cargo",
                description = "Haul timber cargo from Sitapura across the Toll Plaza & Flyover to the Rural Dhaba.",
                recommendedVehicleId = "truck", rewardRupees = 8500, rewardXp = 480, timeLimitSec = 420,
                steps = new List<MissionStepData> {
                    new() { position = new Vector3(1440, 0, 620), radius = 22, label = "Load: Sitapura Cargo Depot", requireStop = true },
                    new() { position = new Vector3(340, 0, 1600), radius = 20, label = "Pass: Jaipur Toll Plaza", requireStop = false },
                    new() { position = new Vector3(0, 6.2f, 1600), radius = 20, label = "Cross: Ajmer Flyover", requireStop = false },
                    new() { position = new Vector3(-1420, 0, 1140), radius = 24, label = "Unload: Rural Dhaba", requireStop = true }
                }
            },
            new MissionData
            {
                id = "m_ambulance_108", title = "108 Emergency Response", missionType = "ambulance",
                description = "Activate siren [E] and rush the patient from Badi Chaupar to Metro Hospital.",
                recommendedVehicleId = "ambulance", rewardRupees = 7200, rewardXp = 420, timeLimitSec = 260,
                steps = new List<MissionStepData> {
                    new() { position = new Vector3(0, 0, -650), radius = 18, label = "Pickup: Badi Chaupar", requireStop = true },
                    new() { position = new Vector3(-1420, 0, 360), radius = 22, label = "ER Bay: Vaishali Hospital", requireStop = true }
                }
            },
            new MissionData
            {
                id = "m_hill_tour", title = "Aravalli Ridge Scenic Drive", missionType = "exploration",
                description = "Climb the scenic Aravalli road east of Pink City to the ridge viewpoint.",
                recommendedVehicleId = "suv", rewardRupees = 5500, rewardXp = 340, timeLimitSec = 300,
                steps = new List<MissionStepData> {
                    new() { position = new Vector3(650, 0, -650), radius = 18, label = "Entry: Aravalli Climb", requireStop = false },
                    new() { position = new Vector3(1150, 26, -980), radius = 22, label = "Ridge Curve", requireStop = false },
                    new() { position = new Vector3(1580, 38, -1380), radius = 24, label = "Summit: Aravalli Viewpoint", requireStop = true }
                }
            }
        };

        public static VehicleSpec GetVehicle(string id)
        {
            foreach (var v in Vehicles)
            {
                if (v.id == id) return v;
            }
            return Vehicles[0];
        }
    }
}
