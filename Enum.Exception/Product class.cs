using System;
using System.Collections.Generic;
using System.Text;

namespace Enum.Exception_
{
    public class Product
    {

        private static int _no = 0;
        public int No { get; }
        public string Name { get; set; }

        private double _price;
        public double Price
        {
            get { return _price; }
            set
            {
                if (value <= 0)
                {
                    throw new PriceMustBeGreaterThanZeroException();
                    

                }
                _price = value;


            }
        }

        public ProductType Type { get; set; }
        public Product (string name, double price, ProductType type)
        {
            _no++;
            No = _no;
            Name = name;
            Price = price;
            Type = type;

        }



    }
}
