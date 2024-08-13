using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jc
{
    public class LayerManager : Singleton<LayerManager>
    {
        [Header("NPC")]
        public LayerMask npcLM;

        [Header("InteractorNPC")]
        public LayerMask InNpcLM;

        [Header("Wall")]
        public LayerMask wallLM;

        [Header("Inventory Slot")]
        public LayerMask slotLM;

        [Header("Player")]
        public LayerMask playerLM;

        [Header("PlayerObject Checker")]
        public LayerMask playerObjectLM;

        [Header("PuzzleTrigger")]
        public LayerMask puzzleLM;

        [Header("Item")]
        public LayerMask itemLM;
    }
}