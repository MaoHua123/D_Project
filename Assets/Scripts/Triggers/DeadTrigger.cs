using System;
using D_Progect.Player;
using UnityEngine;

namespace D_Project.Triggers
{
    public class DeadTrigger : MonoBehaviour
    {
        public PlayerController playerController;
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && playerController != null)
            {
                playerController.TakeDamage(9999);
            }
        }
    }
}