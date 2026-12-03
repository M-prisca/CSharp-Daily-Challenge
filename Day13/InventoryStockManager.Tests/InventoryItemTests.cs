
using System;
using Xunit;

public class InventoryItemTests
{
    [Fact]
    public void Constructor_ValidInitialStock_SetsStock()
    {
        var item = new InventoryItem(10);

        Assert.Equal(10, item.Stock);
    }

    [Fact]
    public void Constructor_ZeroInitialStock_SetsStockToZero()
    {
        var item = new InventoryItem(0);

        Assert.Equal(0, item.Stock);
    }

    [Fact]
    public void Constructor_NegativeInitialStock_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new InventoryItem(-1));
    }

    [Fact]
    public void Restock_PositiveQuantity_IncreasesStock()
    {
        var item = new InventoryItem(10);

        item.Restock(5);

        Assert.Equal(15, item.Stock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Restock_NonPositiveQuantity_ThrowsException(int quantity)
    {
        var item = new InventoryItem(10);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => item.Restock(quantity));

        Assert.Equal(10, item.Stock);
    }

    [Fact]
    public void TryRemoveStock_AvailableQuantity_RemovesStock()
    {
        var item = new InventoryItem(10);

        var result = item.TryRemoveStock(4);

        Assert.True(result);
        Assert.Equal(6, item.Stock);
    }

    [Fact]
    public void TryRemoveStock_ExactAvailableQuantity_EmptiesStock()
    {
        var item = new InventoryItem(10);

        var result = item.TryRemoveStock(10);

        Assert.True(result);
        Assert.Equal(0, item.Stock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    [InlineData(15)]
    public void TryRemoveStock_InvalidQuantity_ReturnsFalse(int quantity)
    {
        var item = new InventoryItem(10);

        var result = item.TryRemoveStock(quantity);

        Assert.False(result);
        Assert.Equal(10, item.Stock);
    }
}
