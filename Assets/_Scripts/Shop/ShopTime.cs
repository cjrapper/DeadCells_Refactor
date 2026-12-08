using UnityEngine;
using System;
namespace DeadCells.Shop
{
    public static class ShopTime
    {
        public static DateTime Now =>DateTime.Now;
        public static int Today=>Now.Year*10000+Now.Month*100+Now.Day;
    }
}
