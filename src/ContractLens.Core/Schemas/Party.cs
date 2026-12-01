namespace ContractLens.Core.Schemas;

/// <summary>A party in a contract, e.g. "Anna Svensson" with the role "landlord".</summary>
public sealed record Party(string Name, string Role);

//record är en typ av enum ska innehålla vad som helst. Vi vet inte vilka värden som kommer dyka upp i förväg. 
//Party representerar en person eller ett företag som ingår i avtalet och vilken roll de har. 