namespace ContractLens.Core.Extraction;

public enum VerificationStatus
{
    Unverified,        // Not checked yet
    Verified,          // Value found in the cited source chunk
    Uncertain,         // Partial match, needs a human look
    NotFoundInSource   // Likely hallucinated
}

//En enum som anger om en uppgift från AI:n stämmer med dokumentet som laddades upp: inte kontrollerad, verifierad, osäker eller påhittad.
//Det är inte själva filen som gör kontrollen. Den bestämmer vilka resultat som enums värden här som kontrollen kan ge. 

