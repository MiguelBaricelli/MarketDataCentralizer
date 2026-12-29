using MarketDataCentralizer.Application.Interfaces;
using MarketDataCentralizer.Application.Services.Dividends;
using MarketDataCentralizer.Domain.Interfaces.Infra.Repository;
using MarketDataCentralizer.Domain.Models;
using Moq;

namespace MarketDataCentralizer.Tests.UnitTests.Services
{
    public class StockDividendsServiceTests
    {

        [Fact]
        public async Task GetDividendResponseAsync_DeveRetornarNull_QuandoSymbolVazio()
        {
            // Arrange
            var mockRepo = new Mock<IAlphaVantageRepository>();
            var mockCacheValidator = new Mock<ICacheValidator>();

            mockCacheValidator.Setup(c => c.CacheValidatorWithSymbolAsync(
                "", "dividends", It.IsAny<Func<Task<StockDividendResponse>>>()))
                .ReturnsAsync((StockDividendResponse)null);

            var service = new StockDividendsService(mockRepo.Object, mockCacheValidator.Object);

            // Act
            var result = await service.GetDividendResponseAsync("");

            // Assert
            Assert.Null(result);
        }
    }
}
