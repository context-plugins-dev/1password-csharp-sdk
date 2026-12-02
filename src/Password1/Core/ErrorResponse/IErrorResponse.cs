using System.Threading;
using System.Threading.Tasks;
using Password1.Core.Models;

namespace Password1.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
