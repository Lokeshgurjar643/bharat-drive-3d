using System.Collections.Generic;
using BharatDrive.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BharatDrive.Gameplay
{
    /// <summary>
    /// Handles drive-in world interactions across all 8 Jaipur districts:
    /// Fuel Stations (refuel & repair), Garage entrance, Landmark discoveries, and 12 Collectible Coins.
    /// </summary>
    public class WorldInteractor : MonoBehaviour
    {
        public List<GameObject> Coins = new();
        private readonly HashSet<string> _discovered = new();
        public string ActivePrompt { get; private set; }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.ActiveVehicle == null || gm.FlowState != GameFlowState.Playing)
            {
                ActivePrompt = null;
                return;
            }

            Vector3 p = gm.ActiveVehicle.transform.position;
            ActivePrompt = null;

            // Rotate & collect coins
            for (int i = 0; i < Coins.Count; i++)
            {
                var c = Coins[i];
                if (c == null || !c.activeSelf) continue;
                c.transform.Rotate(0, 0, 90f * Time.deltaTime);
                if (Vector3.Distance(p, c.transform.position) < 6.5f)
                {
                    c.SetActive(false);
                    gm.AddReward(1500, 100);
                    gm.ShowToast("Collected Jaipur Gold Token! +Rs. 1,500");
                }
            }

            // Landmarks, fuel stations & garage triggers
            var kb = Keyboard.current;
            foreach (var lm in World.RoadNetwork.Landmarks)
            {
                float d = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(lm.position.x, lm.position.z));
                if (d < 45f && _discovered.Add(lm.id))
                {
                    gm.AddReward(500, 80);
                    gm.ShowToast($"Discovered {lm.name}! +Rs. 500");
                }

                if (lm.kind == "fuel" && d < 20f)
                {
                    ActivePrompt = "Refuel & Service (Rs. 250) [F]";
                    if (kb != null && kb.fKey.wasPressedThisFrame)
                        TriggerFuelService(gm);
                }
                else if (lm.kind == "garage" && d < 20f)
                {
                    ActivePrompt = "Enter Jaipur Motors Garage [F]";
                    if (kb != null && kb.fKey.wasPressedThisFrame)
                        gm.SetFlowState(GameFlowState.Garage);
                }
            }
        }

        public void TriggerInteract()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.ActiveVehicle == null || gm.FlowState != GameFlowState.Playing) return;
            Vector3 p = gm.ActiveVehicle.transform.position;
            foreach (var lm in World.RoadNetwork.Landmarks)
            {
                float d = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(lm.position.x, lm.position.z));
                if (lm.kind == "fuel" && d < 20f) { TriggerFuelService(gm); return; }
                if (lm.kind == "garage" && d < 20f) { gm.SetFlowState(GameFlowState.Garage); return; }
            }
        }

        private static void TriggerFuelService(GameManager gm)
        {
            if (gm.SpendRupees(250))
            {
                gm.ActiveVehicle.RepairAndRefuel();
                gm.ShowToast("Refueled & Serviced! Safe travels.");
            }
            else gm.ShowToast("Need Rs. 250 for service.");
        }
    }
}
