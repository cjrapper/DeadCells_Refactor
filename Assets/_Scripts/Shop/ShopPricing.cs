using UnityEngine;
using DeadCells.Data;
namespace DeadCells.Shop
{
    public  class ShopPricing
   {
    public static bool IsSpecial(ShopItemData item,SpecialOffer offer,int todayKey)
        {
            bool isSpecial = offer!=null&&offer.item==item&&offer.dayKey==todayKey;
            return isSpecial;
        }
    public static int GetPrice(ShopItemData item,SpecialOffer offer,int todayKey)
    {
        return IsSpecial(item, offer, todayKey)?item.price*offer.discountPermile/1000:item.price;
    }
    }
}

