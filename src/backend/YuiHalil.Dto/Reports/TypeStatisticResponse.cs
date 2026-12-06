using YuiHalil.Entity.Enums;

namespace YuiHalil.Dto.Reports;

public sealed record TypeStatisticResponse(TransactionType Type, long CompletedCount, long FailedCount, decimal CompletedAmount);
