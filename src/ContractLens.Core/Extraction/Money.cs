namespace ContractLens.Core.Extraction;

/// <summary>An amount with currency and optional period, e.g. 8 500 SEK per month.</summary>
public sealed record Money(decimal Amount, string Currency, string? Period = null);

//frågetecknet för string betyder att värdet får vara tomt och null betyder att man behöver inte ange det. 