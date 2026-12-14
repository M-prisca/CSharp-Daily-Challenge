
using System;
using Xunit;

public class ContactDirectoryTests
{
    [Fact]
    public void AddContact_ShouldAddContactAndIncreaseCount()
    {
        var directory = new ContactDirectory();

        bool result = directory.AddContact("Alice", "0781234567");

        Assert.True(result);
        Assert.Equal(1, directory.Count);
    }

    [Fact]
    public void AddContact_ShouldNotReplaceExistingContact()
    {
        var directory = new ContactDirectory();

        directory.AddContact("Alice", "0781234567");

        bool result = directory.AddContact("alice", "0799999999");

        Assert.False(result);
        Assert.True(directory.TryGetPhoneNumber("ALICE", out string phoneNumber));
        Assert.Equal("0781234567", phoneNumber);
    }

    [Fact]
    public void TryGetPhoneNumber_ShouldReturnFalseForUnknownContact()
    {
        var directory = new ContactDirectory();

        bool result = directory.TryGetPhoneNumber("Unknown", out string phoneNumber);

        Assert.False(result);
        Assert.Equal(string.Empty, phoneNumber);
    }

    [Fact]
    public void RemoveContact_ShouldRemoveExistingContact()
    {
        var directory = new ContactDirectory();
        directory.AddContact("Alice", "0781234567");

        bool result = directory.RemoveContact("ALICE");

        Assert.True(result);
        Assert.Equal(0, directory.Count);
    }

    [Fact]
    public void RemoveContact_ShouldReturnFalseForUnknownContact()
    {
        var directory = new ContactDirectory();

        Assert.False(directory.RemoveContact("Unknown"));
    }

    [Fact]
    public void AddContact_ShouldThrowWhenNameIsInvalid()
    {
        var directory = new ContactDirectory();

        Assert.ThrowsAny<ArgumentException>(
            () => directory.AddContact(" ", "0781234567"));
    }

    [Fact]
    public void AddContact_ShouldThrowWhenPhoneNumberIsInvalid()
    {
        var directory = new ContactDirectory();

        Assert.ThrowsAny<ArgumentException>(
            () => directory.AddContact("Alice", ""));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AllOperations_ShouldThrowWhenNameIsInvalid(string name)
    {
        var directory = new ContactDirectory();

        Assert.ThrowsAny<ArgumentException>(
            () => directory.AddContact(name, "0781234567"));

        Assert.ThrowsAny<ArgumentException>(
            () => directory.TryGetPhoneNumber(name, out _));

        Assert.ThrowsAny<ArgumentException>(
            () => directory.RemoveContact(name));
    }
}
