namespace ContractLens.Evaluation;

public enum FieldOutcome
{
    Correct,       // Matches the expected value
    Missed,        // Expected a value, the LLM gave none
    Hallucinated,  // Expected nothing, the LLM made something up
    Wrong          // Both have values, but they differ
}