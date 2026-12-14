namespace LiveSaver.Web.Relay;

/// <summary>Waar de lokale brug een verbinding naartoe doorgeeft, met de headers die de browser niet kan meesturen.</summary>
public sealed record RelayTarget(Uri WebSocket, IReadOnlyDictionary<string, string> Headers, bool IgnoreCertificateErrors, string SubProtocol = "binary");
