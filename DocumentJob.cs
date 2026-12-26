namespace ReaderProDc;

public sealed record DocumentJob(
    string BuildVersion,
    string ComplianceMode,
    int OcrDpi,
    bool ValidateAcroForm,
    bool VerifyX509Chain
);
