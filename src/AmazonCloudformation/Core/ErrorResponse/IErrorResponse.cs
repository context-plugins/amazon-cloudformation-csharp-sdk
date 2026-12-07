using System.Threading;
using System.Threading.Tasks;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
