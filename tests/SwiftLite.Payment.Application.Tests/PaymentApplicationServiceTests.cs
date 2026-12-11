using Moq;
using Xunit;
using SwiftLite.Payment.Application.DTOs;
using SwiftLite.Payment.Application.Interfaces;
using SwiftLite.Payment.Application.Services;
using SwiftLite.Payment.Domain.Entities;
using SwiftLite.Payment.Domain.Interfaces;
using PaymentEntity = SwiftLite.Payment.Domain.Entities.Payment;
using SwiftLite.Payment.Domain.Enums;
using System.Collections.Generic;

namespace SwiftLite.Payment.Application.Tests;

public class PaymentApplicationServiceTests
{
    [Fact]
    public async Task CreatePaymentAsync_WhenIdempotencyKeyExists_ReturnsExistingPayment()
    {
        // Arrange
        var tripId = Guid.NewGuid();
        const string idempotencyKey = "test-idempotency-001";

        var existingPayment = new PaymentEntity(
            tripId,
            150000,
            idempotencyKey,
            "VND",
            "mock-token"
        );

        var paymentRepository = new Mock<IPaymentRepository>();
        var refundRepository = new Mock<IRefundRepository>();
        var ledgerRepository = new Mock<ILedgerRepository>();
        var paymentGateway = new Mock<IPaymentGateway>();

        paymentRepository
            .Setup(x => x.GetByIdempotencyKeyAsync(idempotencyKey))
            .ReturnsAsync(existingPayment);

        var service = new PaymentApplicationService(
    paymentRepository.Object,
    refundRepository.Object,
    ledgerRepository.Object,
    paymentGateway.Object,
    new Mock<IOutboxService>().Object,
    CreateUnitOfWorkMock().Object
);

        var request = new CreatePaymentRequest
        {
            TripId = tripId,
            Amount = 150000,
            Currency = "VND",
            IdempotencyKey = idempotencyKey,
            PaymentToken = "mock-token"
        };

        // Act
        var result = await service.CreatePaymentAsync(request);

        // Assert
        Assert.Equal(existingPayment.Id, result.Id);

        paymentRepository.Verify(
            x => x.AddAsync(It.IsAny<PaymentEntity>()),
            Times.Never
        );

        paymentGateway.Verify(
            x => x.ChargeAsync(It.IsAny<PaymentEntity>()),
            Times.Never
        );
    }
    [Fact]
public async Task CreatePaymentAsync_WhenGatewaySucceeds_ReturnsSucceededPaymentAndWritesLedger()
{
    // Arrange
    var tripId = Guid.NewGuid();

    var paymentRepository = new Mock<IPaymentRepository>();
    var refundRepository = new Mock<IRefundRepository>();
    var ledgerRepository = new Mock<ILedgerRepository>();
    var paymentGateway = new Mock<IPaymentGateway>();

    paymentGateway
        .Setup(x => x.ChargeAsync(It.IsAny<PaymentEntity>()))
        .ReturnsAsync(true);

    var service = new PaymentApplicationService(
    paymentRepository.Object,
    refundRepository.Object,
    ledgerRepository.Object,
    paymentGateway.Object,
    new Mock<IOutboxService>().Object,
    CreateUnitOfWorkMock().Object
);

    var request = new CreatePaymentRequest
    {
        TripId = tripId,
        Amount = 150000,
        Currency = "VND",
        IdempotencyKey = "test-success-001",
        PaymentToken = "mock-token"
    };

    // Act
    var result = await service.CreatePaymentAsync(request);

    // Assert
    Assert.Equal(PaymentStatus.Succeeded, result.Status);

    paymentRepository.Verify(
        x => x.AddAsync(It.IsAny<PaymentEntity>()),
        Times.Once
    );

    paymentGateway.Verify(
        x => x.ChargeAsync(It.IsAny<PaymentEntity>()),
        Times.Once
    );

    ledgerRepository.Verify(
        x => x.AddRangeAsync(It.IsAny<IEnumerable<LedgerEntry>>()),
        Times.Once
    );
}

[Fact]
public async Task CreatePaymentAsync_WhenGatewayFails_ReturnsFailedPaymentWithoutLedger()
{
    // Arrange
    var tripId = Guid.NewGuid();

    var paymentRepository = new Mock<IPaymentRepository>();
    var refundRepository = new Mock<IRefundRepository>();
    var ledgerRepository = new Mock<ILedgerRepository>();
    var paymentGateway = new Mock<IPaymentGateway>();

    paymentGateway
        .Setup(x => x.ChargeAsync(It.IsAny<PaymentEntity>()))
        .ReturnsAsync(false);

    var service = new PaymentApplicationService(
    paymentRepository.Object,
    refundRepository.Object,
    ledgerRepository.Object,
    paymentGateway.Object,
    new Mock<IOutboxService>().Object,
    CreateUnitOfWorkMock().Object
);

    var request = new CreatePaymentRequest
    {
        TripId = tripId,
        Amount = 150000,
        Currency = "VND",
        IdempotencyKey = "test-failed-001",
        PaymentToken = "mock-token"
    };

    // Act
    var result = await service.CreatePaymentAsync(request);

    // Assert
    Assert.Equal(PaymentStatus.Failed, result.Status);

    paymentGateway.Verify(
        x => x.ChargeAsync(It.IsAny<PaymentEntity>()),
        Times.Once
    );

    ledgerRepository.Verify(
        x => x.AddRangeAsync(It.IsAny<IEnumerable<LedgerEntry>>()),
        Times.Never
    );
}
[Fact]
public async Task CreatePaymentAsync_WhenGatewayThrowsException_MarksPaymentAsFailedAndRethrows()
{
    // Arrange
    var tripId = Guid.NewGuid();

    var paymentRepository = new Mock<IPaymentRepository>();
    var refundRepository = new Mock<IRefundRepository>();
    var ledgerRepository = new Mock<ILedgerRepository>();
    var paymentGateway = new Mock<IPaymentGateway>();

    paymentGateway
        .Setup(x => x.ChargeAsync(It.IsAny<PaymentEntity>()))
        .ThrowsAsync(new Exception("Gateway connection failed"));

    var service = new PaymentApplicationService(
    paymentRepository.Object,
    refundRepository.Object,
    ledgerRepository.Object,
    paymentGateway.Object,
    new Mock<IOutboxService>().Object,
    CreateUnitOfWorkMock().Object
);

    var request = new CreatePaymentRequest
    {
        TripId = tripId,
        Amount = 150000,
        Currency = "VND",
        IdempotencyKey = "test-exception-001",
        PaymentToken = "mock-token"
    };

    // Act & Assert
    await Assert.ThrowsAsync<Exception>(
        () => service.CreatePaymentAsync(request)
    );

    paymentRepository.Verify(
    x => x.UpdateAsync(It.IsAny<PaymentEntity>()),
    Times.Exactly(2)
    );

    ledgerRepository.Verify(
        x => x.AddRangeAsync(It.IsAny<IEnumerable<LedgerEntry>>()),
        Times.Never
    );
}
[Fact]
public async Task CreateRefundAsync_WhenGatewaySucceeds_ReturnsSucceededRefundAndWritesLedger()
{
    // Arrange
    var tripId = Guid.NewGuid();

    var payment = new PaymentEntity(
        tripId,
        150000,
        "refund-test-001",
        "VND",
        "mock-token"
    );

    payment.MarkAsProcessing();
    payment.MarkAsSucceeded();

    var paymentRepository = new Mock<IPaymentRepository>();
    var refundRepository = new Mock<IRefundRepository>();
    var ledgerRepository = new Mock<ILedgerRepository>();
    var paymentGateway = new Mock<IPaymentGateway>();

    paymentRepository
        .Setup(x => x.GetByIdAsync(payment.Id))
        .ReturnsAsync(payment);

    refundRepository
        .Setup(x => x.GetByPaymentIdAsync(payment.Id))
        .ReturnsAsync(new List<Refund>());

    paymentGateway
        .Setup(x => x.RefundAsync(
            payment,
            It.IsAny<Refund>()))
        .ReturnsAsync(true);

    var service = new PaymentApplicationService(
    paymentRepository.Object,
    refundRepository.Object,
    ledgerRepository.Object,
    paymentGateway.Object,
    new Mock<IOutboxService>().Object,
    CreateUnitOfWorkMock().Object
);

    var request = new CreateRefundRequest
    {
        Amount = 50000,
        Reason = "Test successful refund",
        IdempotencyKey = Guid.NewGuid().ToString()
    };

    // Act
    var result = await service.CreateRefundAsync(
        payment.Id,
        request
    );

    // Assert
    Assert.Equal(RefundStatus.Succeeded, result.Status);
    Assert.Equal(50000, result.Amount);

    paymentGateway.Verify(
        x => x.RefundAsync(payment, It.IsAny<Refund>()),
        Times.Once
    );

    ledgerRepository.Verify(
        x => x.AddRangeAsync(It.IsAny<IEnumerable<LedgerEntry>>()),
        Times.Once
    );
}
[Fact]
public async Task CreateRefundAsync_WhenGatewayFails_ReturnsFailedRefundWithoutLedger()
{
    // Arrange
    var payment = new PaymentEntity(
        Guid.NewGuid(),
        150000,
        "refund-failed-001",
        "VND",
        "mock-token"
    );

    payment.MarkAsProcessing();
    payment.MarkAsSucceeded();

    var paymentRepository = new Mock<IPaymentRepository>();
    var refundRepository = new Mock<IRefundRepository>();
    var ledgerRepository = new Mock<ILedgerRepository>();
    var paymentGateway = new Mock<IPaymentGateway>();

    paymentRepository
        .Setup(x => x.GetByIdAsync(payment.Id))
        .ReturnsAsync(payment);

    refundRepository
        .Setup(x => x.GetByPaymentIdAsync(payment.Id))
        .ReturnsAsync(new List<Refund>());

    paymentGateway
        .Setup(x => x.RefundAsync(payment, It.IsAny<Refund>()))
        .ReturnsAsync(false);
var service = new PaymentApplicationService(
    paymentRepository.Object,
    refundRepository.Object,
    ledgerRepository.Object,
    paymentGateway.Object,
    new Mock<IOutboxService>().Object,
    CreateUnitOfWorkMock().Object
);

    var request = new CreateRefundRequest
    {
        Amount = 50000,
        Reason = "Test failed refund",
        IdempotencyKey = Guid.NewGuid().ToString()
    };

    // Act
    var result = await service.CreateRefundAsync(
        payment.Id,
        request
    );

    // Assert
    Assert.Equal(RefundStatus.Failed, result.Status);

    paymentGateway.Verify(
        x => x.RefundAsync(payment, It.IsAny<Refund>()),
        Times.Once
    );

    ledgerRepository.Verify(
        x => x.AddRangeAsync(It.IsAny<IEnumerable<LedgerEntry>>()),
        Times.Never
    );
}
[Fact]
public async Task CreateRefundAsync_WhenPaymentDoesNotExist_ThrowsKeyNotFoundException()
{
    // Arrange
    var paymentId = Guid.NewGuid();

    var paymentRepository = new Mock<IPaymentRepository>();
    var refundRepository = new Mock<IRefundRepository>();
    var ledgerRepository = new Mock<ILedgerRepository>();
    var paymentGateway = new Mock<IPaymentGateway>();

    paymentRepository
        .Setup(x => x.GetByIdAsync(paymentId))
        .ReturnsAsync((PaymentEntity?)null);

    var service = new PaymentApplicationService(
    paymentRepository.Object,
    refundRepository.Object,
    ledgerRepository.Object,
    paymentGateway.Object,
    new Mock<IOutboxService>().Object,
    CreateUnitOfWorkMock().Object
);

    var request = new CreateRefundRequest
    {
        Amount = 50000,
        Reason = "Test refund payment not found",
        IdempotencyKey = Guid.NewGuid().ToString()
    };

    // Act & Assert
    await Assert.ThrowsAsync<KeyNotFoundException>(
        () => service.CreateRefundAsync(paymentId, request)
    );

    paymentGateway.Verify(
        x => x.RefundAsync(
            It.IsAny<PaymentEntity>(),
            It.IsAny<Refund>()),
        Times.Never
    );

    ledgerRepository.Verify(
        x => x.AddRangeAsync(It.IsAny<IEnumerable<LedgerEntry>>()),
        Times.Never
    );
}
[Fact]
public async Task CreateRefundAsync_WhenPaymentIsNotSucceeded_ThrowsInvalidOperationException()
{
    // Arrange
    var payment = new PaymentEntity(
        Guid.NewGuid(),
        150000,
        "refund-invalid-status-001",
        "VND",
        "mock-token"
    );

    var paymentRepository = new Mock<IPaymentRepository>();
    var refundRepository = new Mock<IRefundRepository>();
    var ledgerRepository = new Mock<ILedgerRepository>();
    var paymentGateway = new Mock<IPaymentGateway>();

    paymentRepository
        .Setup(x => x.GetByIdAsync(payment.Id))
        .ReturnsAsync(payment);

    var service = new PaymentApplicationService(
    paymentRepository.Object,
    refundRepository.Object,
    ledgerRepository.Object,
    paymentGateway.Object,
    new Mock<IOutboxService>().Object,
    CreateUnitOfWorkMock().Object
);

    var request = new CreateRefundRequest
    {
        Amount = 50000,
        Reason = "Test invalid payment status",
        IdempotencyKey = Guid.NewGuid().ToString()
    };

    // Act & Assert
    await Assert.ThrowsAsync<InvalidOperationException>(
        () => service.CreateRefundAsync(payment.Id, request)
    );

    paymentGateway.Verify(
        x => x.RefundAsync(
            It.IsAny<PaymentEntity>(),
            It.IsAny<Refund>()),
        Times.Never
    );

    ledgerRepository.Verify(
        x => x.AddRangeAsync(It.IsAny<IEnumerable<LedgerEntry>>()),
        Times.Never
    );
}

private static Mock<IUnitOfWork> CreateUnitOfWorkMock()
{
    var mock = new Mock<IUnitOfWork>();

    mock.Setup(x => x.ExecuteInTransactionAsync(
            It.IsAny<Func<Task>>()))
        .Returns((Func<Task> operation) => operation());

    return mock;
}
}
