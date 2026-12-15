using LibraryControl.Core;
using Moq;
using NUnit.Framework;

namespace LibraryControl.Tests;

[TestFixture]
public class LibraryServiceTests
{
    // Примерен тест. НЕ го изтривайте.
    [Test]
    public void CanBorrow_ZeroBooks_ReturnsTrue()
    {
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);

        bool result = library.CanBorrow(0);

        Assert.That(result, Is.True);
    }


    private LibraryService _libraryService;

    [SetUp]
    public void SetUp()
    {
        _libraryService = new LibraryService(null);
    }

    [TestCase(4, true)]
    [TestCase(5, false)]
    [TestCase(6, false)]
    public void CanBorrow_ReturnsExpectedResult(int currentLoans, bool expected)
    {
        bool result = _libraryService.CanBorrow(currentLoans);

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void CanBorrow_NegativeLoans_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _libraryService.CanBorrow(-1));
    }

    [Test]
    public void CalculateFine_Student_ReturnsCorrectFine()
    {
        
        var mockRateService = new Mock<IDailyRateService>();

        mockRateService
            .Setup(x => x.GetDailyRate("STUDENT"))
            .Returns(0.50m);

        LibraryService libraryService = new LibraryService(mockRateService.Object);

        decimal result = libraryService.CalculateFine(4, "STUDENT");

        Assert.That(result, Is.EqualTo(2.00m));

        mockRateService.Verify(
        x => x.GetDailyRate("STUDENT"),
        Times.Once);
    }

    [Test]
    public void CalculateFine_ZeroDaysLate_ReturnsZeroAndDoesntCallGetDailyRate()
    {
        var mockRateService = new Mock<IDailyRateService>();

        LibraryService libraryservice = new LibraryService(mockRateService.Object);

        decimal result = libraryservice.CalculateFine(0, "STUDENT");
        Assert.That(result, Is.EqualTo(0m));

        mockRateService.Verify(
            x => x.GetDailyRate(It.IsAny<string>()),
            Times.Never());

    }
    // Добавете тестовете от заданията:
    // 1. [TestCase] при 4, 5 и 6 заети книги.
    // 2. Assert.Throws при -1 заети книги.
    // 3. Setup / Returns: дневна ставка 0.50m за "STUDENT".
    // 4. Verify / Times.Once за валидно закъснение.
    // 5. Verify / Times.Never и It.IsAny<string>() при 0 дни.
}
