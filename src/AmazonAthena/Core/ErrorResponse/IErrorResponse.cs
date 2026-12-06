using System.Threading;
using System.Threading.Tasks;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
