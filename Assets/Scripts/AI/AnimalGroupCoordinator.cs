using System.Collections.Generic;
using UnityEngine;

namespace TaigaSurvival.AI
{
    public class AnimalGroupCoordinator : MonoBehaviour
    {
        [SerializeField] private AnimalType coordinatedType = AnimalType.Wolf;
        [SerializeField] private Transform player;
        [SerializeField] private float alarmDistance = 20f;
        [SerializeField] private float bearTerritoryRadius = 25f;

        private readonly List<AnimalAI> members = new();

        private void Start()
        {
            members.AddRange(GetComponentsInChildren<AnimalAI>());
            foreach (var member in members)
            {
                member.SetPlayer(player);
            }
        }

        private void Update()
        {
            if (player == null)
            {
                return;
            }

            if (coordinatedType == AnimalType.Wolf)
            {
                bool alarm = false;
                foreach (var wolf in members)
                {
                    if (Vector3.Distance(wolf.transform.position, player.position) < alarmDistance)
                    {
                        alarm = true;
                        break;
                    }
                }

                if (alarm)
                {
                    foreach (var wolf in members)
                    {
                        wolf.SetPlayer(player);
                    }
                }
            }
            else if (coordinatedType == AnimalType.Bear)
            {
                foreach (var bear in members)
                {
                    if (Vector3.Distance(bear.transform.position, transform.position) < bearTerritoryRadius)
                    {
                        bear.SetPlayer(player);
                    }
                }
            }
        }
    }
}
