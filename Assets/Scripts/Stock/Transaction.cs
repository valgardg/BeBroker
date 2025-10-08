public class Transaction
{
    public Stock Stock;
    public float Shares;
    public float Price;
    public TransactionType Type;

    public Transaction(Stock stock, float shares, float price, TransactionType type)
    {
        Stock = stock;
        Shares = shares;
        Price = price;
        Type = type;
    }
}

public enum TransactionType
{
    Buy,
    Sell
}