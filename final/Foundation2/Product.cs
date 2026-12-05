class Product
{
    private string _name;
    private string _productID;
    private double _pricePerUnit;
    private int _quantity;

    public Product(string name, string productID, double pricePerUnit, int quantity)
    {
        _name = name;
        _productID = productID;
        _pricePerUnit = pricePerUnit;
        _quantity = quantity;
    }
    public string GetProductName()
    {
        return _name;
    }
    public string GetProductID()
    {
        return _productID;
    }
    public double GetUnitPrice()
    {
        return _pricePerUnit;
    }
    public int GetQuantity()
    {
        return _quantity;
    }
    public double TotalCost(int quantity, double  unitPrice)
    {
        return quantity * unitPrice;
    }


}