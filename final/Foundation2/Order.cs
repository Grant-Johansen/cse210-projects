class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
        _products = new List<Product>();
    }
    
    public double GetTotalAmount(string country)
{
    double total = 0;

    foreach (Product product in _products)
    {
        total += product.GetUnitPrice() * product.GetQuantity();
    }

    if (_customer.CustomerLivesInUSA(country))
    {
        total += 5;
    }
    else
    {
        total += 35;
    }

    return Math.Round(total,2);
}
    public string packingLabel()
    {
        string label = "Packing Label:\n";

        foreach (Product product in _products)
        {
            label += $"{product.GetProductName()} - {product.GetProductID()}\n";
        
        }
        return label;
        
    }
    public string shippingLabel()
    {
        return $"Shipping Label- Name: {_customer.GetName()} Address: {_customer.GetAddress()}"; 
    }

    public void AddProduct(Product product)
{
    _products.Add(product);
}

}