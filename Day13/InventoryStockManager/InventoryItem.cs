using System;

public class InventoryItem
{
    public int Stock { get; private set; }

    public InventoryItem(int initialStock)
    {
        if (initialStock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialStock));
        }
        Stock = initialStock;
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }
        Stock += quantity;
    }

    public bool TryRemoveStock(int quantity)
    {
        if (quantity <= 0 || quantity > Stock)
        {
            return false;
        }

        Stock -= quantity;
        return true;
    }
}