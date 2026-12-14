using Xunit;

public class PasswordValidatorTests
{
    [Theory]
    [InlineData("Password123")]
    [InlineData("HELLO123")]
    [InlineData("MyPass!9")]
    public void IsValid_ValidPassword_ReturnsTrue(string password)
    {
        var result = PasswordValidator.IsValid(password);

        Assert.True(result);
    }

    [Theory]
    [InlineData("password123")]
    [InlineData("PASSWORD")]
    [InlineData("Pass123")]
    [InlineData("        ")]
    [InlineData("")]
    public void IsValid_InvalidPassword_ReturnsFalse(string password)
    {
        var result = PasswordValidator.IsValid(password);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_NullPassword_ReturnsFalse()
    {
        var result = PasswordValidator.IsValid(null!);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_ExactlyEightCharacters_ReturnsTrue()
    {
        var result = PasswordValidator.IsValid("Passwor1");

        Assert.True(result);
    }
}