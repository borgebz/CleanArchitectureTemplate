using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CleanArchitecture.Infrastructure.Persistence.Converters;

// SQLite stores a DateTime as text with no time zone. EF Core reads it back as
// DateTimeKind.Unspecified, so JSON has no "Z" and a client reads it as local time.
// All dates in this app are UTC (ADR 0019). This converter marks them as UTC on read.
public sealed class UtcDateTimeConverter()
    : ValueConverter<DateTime, DateTime>(
        v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : DateTime.SpecifyKind(v, DateTimeKind.Utc),
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
