using PSManager.Core.Security;
using Xunit;

namespace PSManager.Core.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Verify_ReturnsTrue_ForCorrectPassword()
    {
        string hash = PasswordHasher.Hash("S3cret!Pass");
        Assert.True(PasswordHasher.Verify("S3cret!Pass", hash));
    }

    [Fact]
    public void Verify_ReturnsFalse_ForWrongPassword()
    {
        string hash = PasswordHasher.Hash("S3cret!Pass");
        Assert.False(PasswordHasher.Verify("wrong", hash));
    }

    [Fact]
    public void Hash_ProducesDifferentHashes_ForSamePassword()
    {
        // salt عشوائي مختلف لكل مرة.
        Assert.NotEqual(PasswordHasher.Hash("samePass1"), PasswordHasher.Hash("samePass1"));
    }

    [Fact]
    public void Verify_ReturnsFalse_ForMalformedStored()
    {
        Assert.False(PasswordHasher.Verify("x", "not-a-valid-hash"));
    }
}
