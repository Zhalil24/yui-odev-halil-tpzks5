using NSubstitute;
using YuiHalil.Bll.Security;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Entity.Entities;
using YuiHalil.Model.Exceptions;

namespace YuiHalil.Tests.Unit.Security;

public sealed class AccessGuardTests
{
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly IAccountRepository _accountRepository = Substitute.For<IAccountRepository>();
    private readonly AccessGuard _sut;

    public AccessGuardTests() => _sut = new AccessGuard(_currentUser, _accountRepository);

    [Fact]
    public void EnsureCanAccessCustomer_AdminAccessingAnyCustomer_DoesNotThrow()
    {
        _currentUser.IsAdmin.Returns(true);

        var exception = Record.Exception(() => _sut.EnsureCanAccessCustomer(42));

        Assert.Null(exception);
    }

    [Fact]
    public void EnsureCanAccessCustomer_CustomerAccessingAnotherCustomer_ThrowsForbidden()
    {
        _currentUser.CustomerId.Returns(1L);

        Assert.Throws<ForbiddenException>(() => _sut.EnsureCanAccessCustomer(2));
    }

    [Fact]
    public async Task EnsureCanAccessAccountAsync_CustomerOwnsAccount_DoesNotThrow()
    {
        _currentUser.CustomerId.Returns(7L);
        _accountRepository.GetCustomerIdAsync(10, Arg.Any<CancellationToken>()).Returns(7L);

        var exception = await Record.ExceptionAsync(() => _sut.EnsureCanAccessAccountAsync(10, CancellationToken.None));

        Assert.Null(exception);
    }

    [Fact]
    public async Task EnsureCanAccessAccountAsync_AccountMissing_ThrowsNotFound()
    {
        _currentUser.CustomerId.Returns(7L);
        _accountRepository.GetCustomerIdAsync(10, Arg.Any<CancellationToken>()).Returns((long?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.EnsureCanAccessAccountAsync(10, CancellationToken.None));
    }

    [Fact]
    public async Task EnsureCanAccessTransactionAsync_CustomerIsReceiver_DoesNotThrow()
    {
        _currentUser.CustomerId.Returns(7L);
        _accountRepository.GetCustomerIdAsync(1, Arg.Any<CancellationToken>()).Returns(3L);
        _accountRepository.GetCustomerIdAsync(2, Arg.Any<CancellationToken>()).Returns(7L);

        var transaction = new Transaction { SourceAccountId = 1, TargetAccountId = 2 };
        var exception = await Record.ExceptionAsync(() => _sut.EnsureCanAccessTransactionAsync(transaction, CancellationToken.None));

        Assert.Null(exception);
    }
}
