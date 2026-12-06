using System;

class Program
{
    static void Main(string[] args)
    {
        //Products
        Product Apples = new Product ("Apples", "ID#:01567", 0.35,5);
        Product Bannanas = new Product ("Bannanas", "ID#:01580", 0.55,3);
        Product Coconut = new Product ("Coconut", "ID#:01585", 2.35,2);
        Product Oreos = new Product ("Oreos", "ID#:01798", 5.30,1);
        Product Cards = new Product ("Cards", "ID#:01230", 1.50,2);
        Product Hammer = new Product ("Hammer", "ID#:00540", 7.35,1);
        Product Legos = new Product ("Legos", "ID#:02102", 22.56,3);
        Product Xbox = new Product ("Xbox", "ID#:02232", 505.32,1);


        //Customers
        Address GrantAddy = new Address ("Roy", "Utah", "6000S 2350W", "USA" );
        Customer Grant = new Customer ("Grant", GrantAddy); 
        Order GrantOrder = new Order (Grant);

        Address SethAddy = new Address ("Layton", "Utah", "3500S 2550W", "USA" );
        Customer Seth = new Customer ("Seth", SethAddy); 
        Order SethOrder = new Order (Seth);

        Address StacyAddy = new Address ("Canmore", "AB", "712C 8 St", "Canada" );
        Customer Stacy = new Customer ("Stacy", StacyAddy); 
        Order StacyOrder = new Order (Stacy);

        GrantOrder.AddProduct(Apples);
        GrantOrder.AddProduct(Bannanas);
        GrantOrder.AddProduct(Coconut);

        SethOrder.AddProduct(Oreos);
        SethOrder.AddProduct(Cards);
        SethOrder.AddProduct(Hammer);

        StacyOrder.AddProduct(Legos);
        StacyOrder.AddProduct(Xbox);

        Console.WriteLine("GRANT'S ORDER");
        Console.WriteLine($"Total Cost: {GrantOrder.GetTotalAmount(GrantAddy.GetCountry()):C2}");
        Console.WriteLine(GrantOrder.packingLabel());
        Console.WriteLine(GrantOrder.shippingLabel());
        Console.WriteLine();

        Console.WriteLine("SETH'S ORDER");
        Console.WriteLine($"Total Cost: {SethOrder.GetTotalAmount(SethAddy.GetCountry()):C2}");
        Console.WriteLine(SethOrder.packingLabel());
        Console.WriteLine(SethOrder.shippingLabel());
        Console.WriteLine();


        Console.WriteLine("STACY'S ORDER");
        Console.WriteLine($"Total Cost: {StacyOrder.GetTotalAmount(StacyAddy.GetCountry()):C2}");
        Console.WriteLine(StacyOrder.packingLabel());
        Console.WriteLine(StacyOrder.shippingLabel());
        Console.WriteLine();

    }
}