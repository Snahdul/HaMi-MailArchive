namespace HaMi.MailArchive;

public union CreateArchiveEnvelopeResult(ArchiveEnvelope, Failed);

public sealed class ArchiveEnvelope
{
    private ArchiveEnvelope(ArchiveIdentity archiveIdentity, SourceObservation observation, ContentIdentity contentIdentity)
    {
        ArchiveIdentity = archiveIdentity;
        Observation = observation;
        ContentIdentity = contentIdentity;
    }

    public ArchiveIdentity ArchiveIdentity { get; }
    public SourceObservation Observation { get; }
    public ContentIdentity ContentIdentity { get; }

    public static CreateArchiveEnvelopeResult Create(ArchiveIdentity archiveIdentity, SourceObservation observation)
    {
        ArgumentNullException.ThrowIfNull(archiveIdentity);
        ArgumentNullException.ThrowIfNull(observation);

        return MessageIdentity.DeriveContentIdentity(observation.OriginalBytes) switch
        {
            ContentIdentity contentIdentity => new ArchiveEnvelope(archiveIdentity, observation, contentIdentity),
            Failed failure => failure
        };
    }
}
