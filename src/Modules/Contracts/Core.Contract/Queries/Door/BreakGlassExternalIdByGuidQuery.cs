using SharedKernel.Messaging;

namespace Core.Contract.Queries.Output;

public sealed record BreakGlassExternalIdByGuidQuery(Guid guid) : IQuery<short>;