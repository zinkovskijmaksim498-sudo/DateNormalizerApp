using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DateNormalizerApp.Tests
{
    [TestClass]
    public class DateTests
    {
        [DataTestMethod]
        [DataRow("5.May"), DataRow("may-5"), DataRow("5 MAY"), DataRow("May,5"), DataRow("5_may"), DataRow("May 05")]
        [DataRow("Operation 5. May amount=1200 UAH")]
        public void AllFormatsGiveSameResult(string line) =>
            Assert.AreEqual("05-May", DateNormalizer.Process(line).Normalized);

        [DataTestMethod]
        [DataRow("31-Feb"), DataRow("0-May"), DataRow("day=0 May 0")]
        public void ImpossibleDatesAreRejected(string line)
        {
            var record = DateNormalizer.Process(line);
            Assert.AreEqual(DateNormalizer.InvalidDate, record.Status);
            Assert.AreEqual(line, record.Result);
        }

        [DataTestMethod]
        [DataRow("Julyfiyfuy16"), DataRow("no date"), DataRow("May 2026"), DataRow("Jul16")]
        public void UnknownTextStaysUnchanged(string line)
        {
            var record = DateNormalizer.Process(line);
            Assert.AreEqual(DateNormalizer.NotRecognized, record.Status);
            Assert.AreEqual(line, record.Result);
        }

        [TestMethod]
        public void LeapDayDependsOnYear()
        {
            Assert.AreEqual(DateNormalizer.InvalidDate, DateNormalizer.Process("29-Feb", 2023).Status);
            Assert.AreEqual("29-Feb", DateNormalizer.Process("29-Feb", 2024).Normalized);
        }

        [TestMethod]
        public void CustomFormatIsApplied()
        {
            Assert.AreEqual("05.05", DateNormalizer.Process("5 May", 2000, "dd.MM").Normalized);
            Assert.AreEqual("Operation 05.07", DateNormalizer.Process("Operation Jul 5", 2000, "dd.MM").Result);
        }

        [TestMethod]
        public void FormatValidation()
        {
            Assert.IsTrue(DateValidator.IsValidFormat("dd-MMM"));
            Assert.IsFalse(DateValidator.IsValidFormat(""));
            Assert.IsFalse(DateValidator.IsValidFormat("%"));
        }

        [DataTestMethod]
        [DataRow("Report 5-Foo", "5", "Foo"), DataRow("Operation 5.мас amount=1204 UAH", "5", "мас"), DataRow("Jug 16", "16", "Jug")]
        public void UnknownMonthStillShowsFoundFields(string line, string day, string month)
        {
            var record = DateNormalizer.Process(line);
            Assert.AreEqual(DateNormalizer.UnknownMonth, record.Status);
            Assert.AreEqual(day, record.Day);
            Assert.AreEqual(month, record.Month);
            Assert.AreEqual("", record.Normalized);
            Assert.AreEqual(line, record.Result);
        }
    }
}
