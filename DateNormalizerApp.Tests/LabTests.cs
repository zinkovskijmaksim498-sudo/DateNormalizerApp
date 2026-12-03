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
        [DataRow("Julyfiyfuy16"), DataRow("5-Foo"), DataRow("no date"), DataRow("May 2026"), DataRow("Jul16")]
        public void UnknownTextStaysUnchanged(string line)
        {
            var record = DateNormalizer.Process(line);
            Assert.AreEqual(DateNormalizer.NotRecognized, record.Status);
            Assert.AreEqual(line, record.Result);
        }
    }
}
