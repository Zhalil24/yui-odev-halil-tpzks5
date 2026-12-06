using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using YuiHalil.Entity.Enums;
using YuiHalil.Model.Transactions;

namespace YuiHalil.Bll.Receipts;

/// <summary>Renders the transaction receipt (dekont) as an A4 PDF with QuestPDF.</summary>
internal static class ReceiptDocument
{
    private const string PrimaryColor = "#1F4E79";
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly TimeZoneInfo TurkeyTime = ResolveTurkeyTimeZone();

    private static readonly Dictionary<TransactionType, string> TypeLabels = new()
    {
        [TransactionType.Deposit] = "Para Yatırma",
        [TransactionType.Withdraw] = "Para Çekme",
        [TransactionType.Transfer] = "Hesaplar Arası Transfer"
    };

    public static byte[] Generate(TransactionView transaction)
        => Document.Create(document => document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(style => style.FontSize(10).FontColor(Colors.Grey.Darken4));

                page.Header().Element(container => ComposeHeader(container, transaction));
                page.Content().PaddingVertical(20).Element(container => ComposeContent(container, transaction));
                page.Footer().Element(ComposeFooter);
            }))
            .GeneratePdf();

    private static void ComposeHeader(IContainer container, TransactionView transaction)
    {
        container.Column(column =>
        {
            column.Item().Row(row =>
            {
                row.RelativeItem().Column(left =>
                {
                    left.Item().Text("YUI Finans").FontSize(20).Bold().FontColor(PrimaryColor);
                    left.Item().Text("İşlem Dekontu").FontSize(12).SemiBold();
                });

                row.ConstantItem(220).Column(right =>
                {
                    right.Item().AlignRight().Text(text =>
                    {
                        text.Span("Dekont No: ").SemiBold();
                        text.Span(transaction.TransactionNo);
                    });
                    right.Item().AlignRight().Text(text =>
                    {
                        text.Span("Düzenlenme: ").SemiBold();
                        text.Span(FormatDate(DateTime.UtcNow));
                    });
                });
            });

            column.Item().PaddingTop(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
        });
    }

    private static void ComposeContent(IContainer container, TransactionView transaction)
    {
        container.Column(column =>
        {
            column.Spacing(16);

            column.Item().Background(Colors.Grey.Lighten4).Padding(14).Row(row =>
            {
                row.RelativeItem().Column(left =>
                {
                    left.Item().Text("İşlem Tutarı").FontColor(Colors.Grey.Darken1);
                    left.Item().Text(FormatMoney(transaction.Amount, transaction.Currency)).FontSize(18).Bold();
                });
                row.ConstantItem(160).AlignRight().AlignMiddle().Text("BAŞARILI").Bold().FontColor(Colors.Green.Darken2);
            });

            if (transaction.SourceAccountId is not null)
            {
                column.Item().Element(c => ComposeParty(c, "Gönderen", transaction.SourceCustomerName, transaction.SourceAccountNo));
            }

            if (transaction.TargetAccountId is not null)
            {
                column.Item().Element(c => ComposeParty(c, "Alıcı", transaction.TargetCustomerName, transaction.TargetAccountNo));
            }

            column.Item().Element(c => ComposeSection(c, "İşlem Bilgileri",
            [
                ("İşlem türü", TypeLabels[transaction.Type]),
                ("İşlem no", transaction.TransactionNo),
                ("İşlem tarihi", FormatDate(transaction.CompletedAt ?? transaction.CreatedAt)),
                ("Açıklama", string.IsNullOrWhiteSpace(transaction.Description) ? "-" : transaction.Description)
            ]));
        });
    }

    private static void ComposeParty(IContainer container, string title, string? customerName, string? accountNo)
        => ComposeSection(container, title,
        [
            ("Ad soyad", customerName ?? "-"),
            ("Hesap no", accountNo ?? "-")
        ]);

    private static void ComposeSection(IContainer container, string title, IReadOnlyList<(string Label, string Value)> rows)
    {
        container.Column(column =>
        {
            column.Item().PaddingBottom(4).Text(title).FontSize(12).SemiBold().FontColor(PrimaryColor);
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(130);
                    columns.RelativeColumn();
                });

                foreach (var (label, value) in rows)
                {
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(5).Text(label).SemiBold();
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(5).Text(value);
                }
            });
        });
    }

    private static void ComposeFooter(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
            column.Item().PaddingTop(6).AlignCenter()
                .Text("Bu dekont YUI Finans tarafından elektronik ortamda oluşturulmuştur. Örnek amaçlıdır, mali değeri yoktur.")
                .FontSize(8)
                .FontColor(Colors.Grey.Darken1);
        });
    }

    private static string FormatMoney(decimal amount, string currency)
        => $"{amount.ToString("N2", Turkish)} {currency}";

    // Receipts show Turkey local time; the database stores UTC.
    private static string FormatDate(DateTime utc)
        => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), TurkeyTime)
            .ToString("dd.MM.yyyy HH:mm:ss", Turkish);

    private static TimeZoneInfo ResolveTurkeyTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
        }
        catch (TimeZoneNotFoundException)
        {
            // Containers without time zone data: Türkiye uses a fixed UTC+3 offset.
            return TimeZoneInfo.CreateCustomTimeZone("Türkiye", TimeSpan.FromHours(3), "Türkiye", "Türkiye");
        }
    }
}
