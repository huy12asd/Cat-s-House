using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace WebBanMeoOnline.Models
{
    
    public class ShoppingCart
    {
        public List<ShoppingCartItem> Items { get; set; } 
        public ShoppingCart()
        {
            this.Items = new List<ShoppingCartItem>();
        }
        public void AddToCart(ShoppingCartItem item)
        {
            var checkExists = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (checkExists == null)
            {
                item.Quantity = 1; // Mặc định mỗi sản phẩm 1 cái
                Items.Add(item);
            }
            else
            {
                checkExists.Quantity += 1;
            }
            // Nếu đã tồn tại thì bỏ qua, không làm gì cả
        }

        public void Remove(int id)
        {
           var checkExits = Items.SingleOrDefault(i => i.ProductId  == id);
            if (checkExits != null)
            {
                Items.Remove(checkExits);
              
            }
            
        }
        
        public decimal GetTotalPrice()
        {
            return Items.Sum(i => i.TotalPrice);
        }
        public int GetTotalQuantity()
        {
            return Items.Sum(i => i.Quantity);
        }

        public void ClearCart()
        {
            Items.Clear();
        }

    }
    public class ShoppingCartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }

        public string Alias { get; set; }
        public string CategoryName { get; set; }
        public string ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => Price * Quantity;
    }
}