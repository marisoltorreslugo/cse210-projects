using System.Collections.Generic;
public class Order
{
  private List<Product> _products;
  private Customer _customer;

  public Order(Customer customer)
  {
    _products = new List<Product>();
    _customer = customer;
  }

  public void AddProduct(Product product)
  {
    _products.Add(product);
  }

  private decimal GetShippingCost()
  {
    if (_customer.LiveInUsa())
    {
      return 5.00m;
    }
    return 35.00m;
  }

  public decimal GetTotalCost()
  {
    decimal total = 0;
    foreach (Product product in _products)
    {
      total += product.GetTotalCost();
    }
    decimal totalCost = total + GetShippingCost();

    return totalCost;
  }

  public string GetPackingLabel()
  {
    string packingLabel = "";
    foreach (Product product in _products)
    {
      packingLabel += $"{product.GetName()} - {product.GetProductId()}\n";
    }
    return packingLabel.TrimEnd();
  }

  public string GetShippingLabel()
  {
    string shippingLabel = $"{_customer.GetName()}\n{_customer.GetAddress()}";
    return shippingLabel;
  }
}