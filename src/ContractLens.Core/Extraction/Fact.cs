namespace ContractLens.Core.Extraction;

/// <summary>One value extracted by the LLM, plus where it claims to have found it.</summary>
public sealed record Fact<T>(T Value, int SourceChunkId)
{
    public VerificationStatus Status { get; init; } = VerificationStatus.Unverified;
}

//Fact<T> är en uppgift som AI har plockat ut. Så den här filen representerar en uppgift. 
//SourceChunkId: vilket stycke den säger att uppgiften står i. 
//Value: vad AI:n hittade
//Status: stämpeln, som börjar som Unverified. 