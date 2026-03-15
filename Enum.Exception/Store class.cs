using System;
using System.Collections.Generic;
using System.Text;

namespace Enum.Exception_
{
    public class Store
    {

        public Product[] Products = new Product[0];

        public void AddProduct(Product product)
        {
            Product[] newProducts = new Product[Products.Length + 1];

            for (int i = 0; i < Products.Length; i++)
            {
                newProducts[i] = Products[i];

            }
            newProducts[Products.Length] = product;

            Products = newProducts;
        }

        public void  RemoveProductByNo(int no)
        {
            int index = -1;
            for (int i=0; i<Products.Length; i++)
            {
                if (Products[i].No==no)
                {
                    index = i;
                    break;

                }
            }

            if (index == -1)
            {
                Console.WriteLine("Bele mehsul yoxdur");
                return;

            }
             

            Product[] newProducts = new Product[Products.Length - 1];
            int j = 0;
            for(int i=0; i<Products.Length;i++)
            {
                if(i != index)
                {
                    newProducts [j] = Products[i];
                    j++;


                }
            }
            Products = newProducts;
        }

        public Product GetProduct(int? no)
        {
            if (no == null)
                return null;
            for(int i=0; i<Products.Length; i++)
            {
                if (Products[i].No==no)
                {
                    return Products[i];
                }
            }

            return null;

        }

        public Product[] FilterProductsByType(ProductType type)
        {
            int count = 0;
            
            for(int i=0; i<Products.Length; i++)
            {
                if (Products[i].Type == type)
                    count++;

            }
            Product[] result = new Product[count];
            int j = 0;
            for (int i=0; i<Products.Length; i++)
            {
                if (Products[i]. Type == type)
                {
                    result[j] = Products[i];
                    j++;

                }
            }
            return result;

        }

        public Product[] FilterProductByName(string name)
        {
            int count = 0;
            for(int i =0; i<Products.Length; i++)
            {
                if (Products[i].Name.Contains(name))
                    count++;


            }
            Product[] result = new Product[count];
            int j = 0;

            for(int i=0; i<Products.Length;i++)
            {
                if (Products[i].Name.Contains(name))
                {
                    result[j] = Products[i];
                    j++;


                }
            }
            return result;


        }

    }
}
