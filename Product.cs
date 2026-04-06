using System;

namespace StoreApp
{
    public class Product
    {
        // 1. Fields
        private string id;
        private string name;
        private decimal price;
        private int stock;

        // 2. Properties
        public string Id 
        { 
            get { return id; } 
            // รหัสสินค้าต้องเป็นตัวอ่านอย่างเดียวหลังจากสร้างเสร็จ
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public decimal Price
        {
            get { return price; }
            set 
            { 
                if (value < 0)
                {
                    price = 0;
                }
                else
                {
                    price = value;
                }
            }
        }

        public int Stock
        {
            get { return stock; }
            set { stock = value; }
        }

        // 3. Constructor สำหรับรับค่าเริ่มต้นตอนสร้าง Object
        public Product(string id, string name, decimal price, int stock)
        {
            this.id = id;
            this.name = name;
            // ใช้ property Price เพื่อให้เงื่อนไขการตรวจสอบทำงาน
            this.Price = price; 
            this.stock = stock;
        }
    }
}
