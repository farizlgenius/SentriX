using SharedKernel.Messaging;

namespace Core.Contract.Queries.Output;

public sealed record BuzzerExternalIdByGuidQuery(Guid guid) : IQuery<short>;