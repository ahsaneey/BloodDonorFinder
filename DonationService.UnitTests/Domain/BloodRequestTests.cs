using DonationService.Domain.Entities;
using DonationService.Domain.Enums;
using Xunit;

namespace DonationService.UnitTests.Domain;

public class BloodRequestTests
{
    [Fact]
    public void Approve_WhenRequestIsPending_ShouldChangeStatusToActive()
    {
        // Arrange
        var request = new BloodRequest
        {
            Status = RequestStatus.Pending
        };

        // Act
        request.Approve();

        // Assert
        Assert.Equal(RequestStatus.Active, request.Status);
    }
    // negative testing using [theory]
    [Theory]
    [InlineData(RequestStatus.Active)]
    [InlineData(RequestStatus.Rejected)]
    [InlineData(RequestStatus.Expired)]
    [InlineData(RequestStatus.Cancelled)]
    [InlineData(RequestStatus.Fulfilled)]
    public void Approve_WhenRequestIsNotPending_ShouldThrowException(
    RequestStatus status)
    {
        // Arrange
        var request = new BloodRequest
        {
            Status = status
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => request.Approve());

        Assert.Equal(status, request.Status);
    }
    [Fact] // test the reject method
    public void Reject_WhenRequestIsPending_ShouldChangeStatusToRejected()
    {
        // Arrange
        var request = new BloodRequest
        {
            Status = RequestStatus.Pending
        };

        // Act
        request.Reject();

        // Assert
        Assert.Equal(RequestStatus.Rejected, request.Status);
        Assert.NotNull(request.UpdatedAt);
    }  
    [Theory]  // negative test in reject
    [InlineData(RequestStatus.Active)]
    [InlineData(RequestStatus.Rejected)]
    [InlineData(RequestStatus.Expired)]
    [InlineData(RequestStatus.Cancelled)]
    [InlineData(RequestStatus.Fulfilled)]
    public void Reject_WhenRequestIsNotPending_ShouldThrowException(
    RequestStatus status)
    {
        // Arrange
        var request = new BloodRequest
        {
            Status = status
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => request.Reject());

        Assert.Equal(status, request.Status);
    }
    [Fact] // test cancel()
    public void Cancel_WhenRequestIsActive_ShouldChangeStatusToCancelled()
    {
        // Arrange
        var request = new BloodRequest
        {
            Status = RequestStatus.Active
        };

        // Act
        request.Cancel();

        // Assert
        Assert.Equal(RequestStatus.Cancelled, request.Status);
        Assert.NotNull(request.UpdatedAt);
    }
    [Theory]
    [InlineData(RequestStatus.Pending)]
    [InlineData(RequestStatus.Rejected)]
    [InlineData(RequestStatus.Expired)]
    [InlineData(RequestStatus.Cancelled)]
    [InlineData(RequestStatus.Fulfilled)]
    public void Cancel_WhenRequestIsNotActive_ShouldThrowException(
    RequestStatus status)
    {
        // Arrange
        var request = new BloodRequest
        {
            Status = status
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => request.Cancel());

        Assert.Equal(status, request.Status);
    }
    [Fact]
    public void Fulfill_WhenRequestIsActive_ShouldChangeStatusToFulfilled()
    {
        // Arrange
        var request = new BloodRequest
        {
            Status = RequestStatus.Active
        };

        // Act
        request.Fulfill();

        // Assert
        Assert.Equal(RequestStatus.Fulfilled, request.Status);
        Assert.NotNull(request.UpdatedAt);
    }
    [Theory]
    [InlineData(RequestStatus.Pending)]
    [InlineData(RequestStatus.Rejected)]
    [InlineData(RequestStatus.Expired)]
    [InlineData(RequestStatus.Cancelled)]
    [InlineData(RequestStatus.Fulfilled)]
    public void Fulfill_WhenRequestIsNotActive_ShouldThrowException(
    RequestStatus status)
    {
        // Arrange
        var request = new BloodRequest
        {
            Status = status
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => request.Fulfill());

        Assert.Equal(status, request.Status);
    }
    [Fact]
    public void Expire_WhenRequestIsActive_ShouldChangeStatusToExpired()
    {
        // Arrange
        var request = new BloodRequest
        {
            Status = RequestStatus.Active
        };

        // Act
        request.Expire();

        // Assert
        Assert.Equal(RequestStatus.Expired, request.Status);
        Assert.NotNull(request.UpdatedAt);
    }
    [Theory]
    [InlineData(RequestStatus.Pending)]
    [InlineData(RequestStatus.Rejected)]
    [InlineData(RequestStatus.Expired)]
    [InlineData(RequestStatus.Cancelled)]
    [InlineData(RequestStatus.Fulfilled)]
    public void Expire_WhenRequestIsNotActive_ShouldThrowException(
    RequestStatus status)
    {
        // Arrange
        var request = new BloodRequest
        {
            Status = status
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => request.Expire());

        Assert.Equal(status, request.Status);
    }
}