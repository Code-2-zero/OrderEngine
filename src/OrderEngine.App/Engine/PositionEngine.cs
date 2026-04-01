using OrderEngine.App.Models;

namespace OrderEngine.App.Engine;

public class PositionEngine
{
    private int _netQuantity = 0;
    private decimal _avgPrice = 0;
    private decimal _realizedPnL = 0;
    private decimal _lastMarketPrice = 0;

    public int NetQuantity => _netQuantity;
    public decimal AvgPrice => _avgPrice;
    public decimal RealizedPnL => _realizedPnL;
    public decimal UnrealizedPnL => _netQuantity * (_lastMarketPrice - _avgPrice);

    public void Fill(Side side, int quantity, decimal price)
    {
        if (side == Side.Buy)
        {
            // Buying increases position
            decimal totalCost = (_avgPrice * _netQuantity) + (price * quantity);
            _netQuantity += quantity;
            _avgPrice = _netQuantity == 0 ? 0 : totalCost / _netQuantity;
        }
        else
        {
            // Selling reduces position, realize PnL
            _realizedPnL += quantity * (price - _avgPrice);
            _netQuantity -= quantity;

            if (_netQuantity == 0)
                _avgPrice = 0;
        }
    }

    public void UpdateMarketPrice(decimal price)
    {
        _lastMarketPrice = price;
    }

    public void Print()
    {
        Console.WriteLine("=== POSITION ===");
        Console.WriteLine($"  NetQty:        {_netQuantity}");
        Console.WriteLine($"  AvgPrice:      {_avgPrice:F4}");
        Console.WriteLine($"  RealizedPnL:   {_realizedPnL:F4}");
        Console.WriteLine($"  UnrealizedPnL: {UnrealizedPnL:F4}");
        Console.WriteLine($"  MarketPrice:   {_lastMarketPrice:F4}");
    }
}