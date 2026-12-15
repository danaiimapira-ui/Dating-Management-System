using System.Globalization;
using DateConnect.Controls;

namespace DateConnect.Tests;

[TestClass]
public sealed class SearchHistoryControlTests
{
    private static readonly DateTime Wednesday = new DateTime(2026, 12, 16, 15, 0, 0);
    private CultureInfo originalCulture = CultureInfo.CurrentCulture;

    [TestInitialize]
    public void UseBritishDates()
    {
        originalCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-GB");
    }

    [TestCleanup]
    public void RestoreCulture()
    {
        CultureInfo.CurrentCulture = originalCulture;
    }

    [TestMethod]
    public void GetDateGroup_EarlierToday_ReturnsToday()
    {
        DateTime searchDate = new DateTime(2026, 12, 16, 9, 0, 0);

        string group = SearchHistoryControl.GetDateGroup(searchDate, Wednesday);

        Assert.AreEqual(SearchHistoryControl.GroupToday, group);
    }

    [TestMethod]
    public void GetDateGroup_MidnightToday_ReturnsToday()
    {
        DateTime searchDate = new DateTime(2026, 12, 16, 0, 0, 0);

        string group = SearchHistoryControl.GetDateGroup(searchDate, Wednesday);

        Assert.AreEqual(SearchHistoryControl.GroupToday, group);
    }

    [TestMethod]
    public void GetDateGroup_LastMinuteOfYesterday_ReturnsYesterday()
    {
        DateTime searchDate = new DateTime(2026, 12, 15, 23, 59, 0);

        string group = SearchHistoryControl.GetDateGroup(searchDate, Wednesday);

        Assert.AreEqual(SearchHistoryControl.GroupYesterday, group);
    }

    [TestMethod]
    public void GetDateGroup_MondayMidnight_ReturnsEarlierThisWeek()
    {
        DateTime searchDate = new DateTime(2026, 12, 14, 0, 0, 0);

        string group = SearchHistoryControl.GetDateGroup(searchDate, Wednesday);

        Assert.AreEqual(SearchHistoryControl.GroupThisWeek, group);
    }

    [TestMethod]
    public void GetDateGroup_SundayBeforeThisWeek_ReturnsOlder()
    {
        DateTime searchDate = new DateTime(2026, 12, 13, 23, 59, 0);

        string group = SearchHistoryControl.GetDateGroup(searchDate, Wednesday);

        Assert.AreEqual(SearchHistoryControl.GroupOlder, group);
    }

    [TestMethod]
    public void GetDateGroup_NowIsMondayAndSearchOnSunday_ReturnsYesterday()
    {
        DateTime monday = new DateTime(2026, 12, 14, 10, 0, 0);
        DateTime searchDate = new DateTime(2026, 12, 13, 20, 0, 0);

        string group = SearchHistoryControl.GetDateGroup(searchDate, monday);

        Assert.AreEqual(SearchHistoryControl.GroupYesterday, group);
    }

    [TestMethod]
    public void FormatTime_Today_ShowsOnlyTime()
    {
        DateTime searchDate = new DateTime(2026, 12, 16, 9, 5, 0);

        string text = SearchHistoryControl.FormatTime(searchDate, SearchHistoryControl.GroupToday);

        Assert.AreEqual("09:05", text);
    }

    [TestMethod]
    public void FormatTime_EarlierThisWeek_ShowsDayAndTime()
    {
        DateTime searchDate = new DateTime(2026, 12, 14, 14, 32, 0);

        string text = SearchHistoryControl.FormatTime(searchDate, SearchHistoryControl.GroupThisWeek);

        Assert.AreEqual("Mon 14:32", text);
    }

    [TestMethod]
    public void FormatTime_Older_ShowsFullDate()
    {
        DateTime searchDate = new DateTime(2026, 12, 3, 14, 32, 0);

        string text = SearchHistoryControl.FormatTime(searchDate, SearchHistoryControl.GroupOlder);

        Assert.AreEqual("3 Dec 2026", text);
    }

    [TestMethod]
    public void FormatTimeWithDay_Yesterday_AddsTheWordYesterday()
    {
        DateTime searchDate = new DateTime(2026, 12, 15, 14, 32, 0);

        string text = SearchHistoryControl.FormatTimeWithDay(searchDate, Wednesday);

        Assert.AreEqual("yesterday 14:32", text);
    }
}
