using System.Data;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using YuiHalil.Bll.Security;
using YuiHalil.Bll.Services;
using YuiHalil.Dal.Repositories.Interfaces;
using YuiHalil.Dto.Transactions;
using YuiHalil.Entity.Entities;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Exceptions;

namespace YuiHalil.Tests.Unit.Services;

public sealed class TransactionServiceTests
{
    private readonly IAccountRepository _accountRepository = Substitute.For<IAccountRepository>();
    private readonly ITransactionRepository _transactionRepository = Substitute.For<ITransactionRepository>();
    private readonly IAccessGuard _accessGuard = Substitute.For<IAccessGuard>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly TransactionService _sut;

    public TransactionServiceTests()
    {
        _transactionRepository.GetNextTransactionSequenceAsync(Arg.Any<CancellationToken>()).Returns(1L);
        _accountRepository.GetIdByAccountNoAsync("YH0000000001", Arg.Any<CancellationToken>()).Returns(1L);
        _accountRepository.GetIdByAccountNoAsync("YH0000000002", Arg.Any<CancellationToken>()).Returns(2L);

        // Run the delegate directly: the unit under test is the business flow, not the database transaction.
        _unitOfWork
            .ExecuteInTransactionAsync(Arg.Any<Func<Task<Transaction>>>(), Arg.Any<CancellationToken>(), Arg.Any<IsolationLevel>())
            .Returns(call => call.Arg<Func<Task<Transaction>>>()());

        _sut = new TransactionService(
            _accountRepository,
            _transactionRepository,
            _accessGuard,
            _unitOfWork,
            NullLogger<TransactionService>.Instance);
    }

    [Fact]
    public async Task TransferAsync_SameSourceAndTarget_ThrowsWithoutRecordingTransaction()
    {
        var request = new TransferRequest(1, "YH0000000001", 10m, null);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => _sut.TransferAsync(request, CancellationToken.None));

        Assert.Equal(ErrorCodes.SameAccountTransfer, exception.ErrorCode);
        await _transactionRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task TransferAsync_SufficientBalance_MovesMoneyAndRecordsCompletedTransaction()
    {
        var source = CreateAccount(1, balance: 100m);
        var target = CreateAccount(2, balance: 5m);
        _accountRepository.GetForUpdateAsync(Arg.Any<IReadOnlyCollection<long>>(), Arg.Any<CancellationToken>())
            .Returns(new List<Account> { source, target });

        var result = await _sut.TransferAsync(new TransferRequest(1, "yh0000000002", 40m, "rent"), CancellationToken.None);

        Assert.Equal(60m, source.Balance);
        Assert.Equal(45m, target.Balance);
        Assert.Equal(TransactionStatus.Completed, result.Status);
        Assert.Equal(TransactionType.Transfer, result.Type);
        Assert.StartsWith("TRX", result.TransactionNo);
    }

    [Fact]
    public async Task TransferAsync_InsufficientBalance_ThrowsAndRecordsFailedTransaction()
    {
        var source = CreateAccount(1, balance: 10m);
        var target = CreateAccount(2, balance: 0m);
        _accountRepository.GetForUpdateAsync(Arg.Any<IReadOnlyCollection<long>>(), Arg.Any<CancellationToken>())
            .Returns(new List<Account> { source, target });

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _sut.TransferAsync(new TransferRequest(1, "YH0000000002", 40m, null), CancellationToken.None));

        Assert.Equal(ErrorCodes.InsufficientBalance, exception.ErrorCode);
        Assert.Equal(10m, source.Balance);
        await _transactionRepository.Received(1).AddAsync(
            Arg.Is<Transaction>(t => t.Status == TransactionStatus.Failed && t.FailureReason == ErrorCodes.InsufficientBalance),
            Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task TransferAsync_TargetAccountPassive_ThrowsAccountInactive()
    {
        var source = CreateAccount(1, balance: 100m);
        var target = CreateAccount(2, balance: 0m, status: AccountStatus.Passive);
        _accountRepository.GetForUpdateAsync(Arg.Any<IReadOnlyCollection<long>>(), Arg.Any<CancellationToken>())
            .Returns(new List<Account> { source, target });

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _sut.TransferAsync(new TransferRequest(1, "YH0000000002", 40m, null), CancellationToken.None));

        Assert.Equal(ErrorCodes.AccountInactive, exception.ErrorCode);
        Assert.Equal(100m, source.Balance);
    }

    [Fact]
    public async Task TransferAsync_UnknownTargetAccountNo_ThrowsNotFoundWithoutFailedRecord()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _sut.TransferAsync(new TransferRequest(1, "YH0000000099", 40m, null), CancellationToken.None));

        Assert.Equal(ErrorCodes.AccountNotFound, exception.ErrorCode);
        await _transactionRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task WithdrawAsync_DebitRejectedForLowBalance_ThrowsInsufficientBalance()
    {
        _accountRepository.TryDebitAsync(1, 50m, Arg.Any<DateTime>(), Arg.Any<CancellationToken>()).Returns(false);
        _accountRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(CreateAccount(1, balance: 20m));

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _sut.WithdrawAsync(1, new CashOperationRequest(50m, null), CancellationToken.None));

        Assert.Equal(ErrorCodes.InsufficientBalance, exception.ErrorCode);
    }

    [Fact]
    public async Task DepositAsync_AccountPassive_ThrowsAccountInactive()
    {
        _accountRepository.TryCreditAsync(1, 50m, Arg.Any<DateTime>(), Arg.Any<CancellationToken>()).Returns(false);
        _accountRepository.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(CreateAccount(1, balance: 0m, status: AccountStatus.Passive));

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _sut.DepositAsync(1, new CashOperationRequest(50m, null), CancellationToken.None));

        Assert.Equal(ErrorCodes.AccountInactive, exception.ErrorCode);
    }

    [Fact]
    public async Task DepositAsync_ActiveAccount_RecordsCompletedDeposit()
    {
        _accountRepository.TryCreditAsync(1, 50m, Arg.Any<DateTime>(), Arg.Any<CancellationToken>()).Returns(true);

        var result = await _sut.DepositAsync(1, new CashOperationRequest(50m, "salary"), CancellationToken.None);

        Assert.Equal(TransactionType.Deposit, result.Type);
        Assert.Equal(TransactionStatus.Completed, result.Status);
        Assert.Null(result.SourceAccountId);
        Assert.Equal(1, result.TargetAccountId);
        Assert.NotNull(result.CompletedAt);
    }

    private static Account CreateAccount(long id, decimal balance, AccountStatus status = AccountStatus.Active) => new()
    {
        Id = id,
        AccountNo = $"YH{id:D10}",
        CustomerId = id,
        Currency = "TRY",
        Balance = balance,
        Status = status
    };
}
