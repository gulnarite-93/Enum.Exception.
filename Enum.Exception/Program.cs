namespace Enum.Exception_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Store store = new Store();
            while (true)
            {

                Console.WriteLine("_____Menu_____");

                Console.WriteLine("1-Mehsul elave et");

                Console.WriteLine("2-Nomreye gore mehsulu sil");

                Console.WriteLine("3-Type gore filter et");

                Console.WriteLine("4-Ada gore filter et");

                Console.WriteLine("0 -Çıxış");

                string secim = Console.ReadLine();

                if(secim =="1")
                {
                    try
                    {
                        Console.WriteLine("Mehsul adi: ");
                        string name = Console.ReadLine();

                        Console.WriteLine("Qiymet: ");
                        double price = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Type sec: ");
                        Console.WriteLine("0-Baker 1-Drink 2-Meat 3-Diary");
                        int typeIndex = Convert.ToInt32(Console.ReadLine());

                        ProductType type = (ProductType)typeIndex;
                        Product product = new Product(name, price, type);

                        store.AddProduct(product);
                        Console.WriteLine("Mehsul elave edildi");



                    }
                    catch(PriceMustBeGreaterThanZeroException ex)
                    {
                        Console.WriteLine(ex.Message);

                    }
                }

                else if(secim=="2")
                {
                    Console.WriteLine("Silinecek mehsul nomresi: ");

                    int no = Convert.ToInt32(Console.ReadLine());

                    store.RemoveProductByNo(no);

                }

                else if(secim =="3")
                {
                    Console.WriteLine("Type sec: ");

                    Console.WriteLine("0-Baker 1-Drink 2-Meat 3-Dairy");

                    int typeIndex = Convert.ToInt32(Console.ReadLine());

                    ProductType type = (ProductType)typeIndex;

                    Product[] result = store.FilterProductsByType(type);

                    for(int i=0; i<result.Length;i++)
                    {
                        Console.WriteLine(result[i].No + " " + result[i].Name + " " + result[i].Price);

                    }


                }

                else if(secim =="4")
                {
                    Console.WriteLine("Axtarilan ad: ");

                    string name = Console.ReadLine();

                    Product[] result = store.FilterProductByName(name);

                    for(int i = 0; i<result.Length; i++)
                    {
                        Console.WriteLine(result[i].No + " " + result[i].Name + " " + result[i].Price);
                    }
                }

                else if (secim =="0")
                {
                    break;

                }



                       














                        
                
                 
                
                
                
                
                }








            }
        }
    }
