using UnityEngine;
using System.Collections.Generic;
namespace DeadCells.Player
{
    public class PlayerShopRecord
    {
        public Dictionary<(int date,string itemId),int>boughtToday;
    }
}
