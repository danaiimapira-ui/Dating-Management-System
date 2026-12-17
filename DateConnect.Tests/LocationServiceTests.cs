using DateConnect.Matching;

namespace DateConnect.Tests;

[TestClass]
public sealed class LocationServiceTests
{
    [TestMethod]
    public void EditDistance_IdenticalWords_ReturnsZero()
    {
        string first = "Curepipe";
        string second = "Curepipe";

        int distance = LocationService.EditDistance(first, second);

        Assert.AreEqual(0, distance);
    }

    [TestMethod]
    public void EditDistance_OneChangedLetter_ReturnsOne()
    {
        string first = "Rose Hill";
        string second = "Rose Hall";

        int distance = LocationService.EditDistance(first, second);

        Assert.AreEqual(1, distance);
    }

    [TestMethod]
    public void EditDistance_KittenAndSitting_ReturnsThree()
    {
        string first = "kitten";
        string second = "sitting";

        int distance = LocationService.EditDistance(first, second);

        Assert.AreEqual(3, distance);
    }

    [TestMethod]
    public void EditDistance_FirstWordEmpty_ReturnsLengthOfSecond()
    {
        string first = "";
        string second = "Moka";

        int distance = LocationService.EditDistance(first, second);

        Assert.AreEqual(4, distance);
    }

    [TestMethod]
    public void EditDistance_SecondWordEmpty_ReturnsLengthOfFirst()
    {
        string first = "Moka";
        string second = "";

        int distance = LocationService.EditDistance(first, second);

        Assert.AreEqual(4, distance);
    }

    [TestMethod]
    public void EditDistance_DifferentCapitalLetter_CountsAsOneChange()
    {
        string first = "moka";
        string second = "Moka";

        int distance = LocationService.EditDistance(first, second);

        Assert.AreEqual(1, distance);
    }
}
