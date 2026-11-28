using System;
public class Address
{
  private string _street;
  private string _city;
  private string _state;
  private string _country;

  public Address(string street, string city, string state, string country)
  {
    _street = street;
    _city = city;
    _state = state;
    _country = country;
  }

  public bool IsInUsa()
  {
    bool isInUsa = _country.Equals("USA", StringComparison.OrdinalIgnoreCase);
    return isInUsa;
  }

  public string GetFullAddress()
  {
    string fullAddress = $"{_street}\n{_city}, {_state}\n{_country}";
    return fullAddress;
  }
}