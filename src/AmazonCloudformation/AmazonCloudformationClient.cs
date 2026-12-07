using System.Net.Http;
using AmazonCloudformation.Api;
using AmazonCloudformation.Core;
using AmazonCloudformation.Core.Configuration;
using AmazonCloudformation.Core.Logging;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation;

/// <summary>
/// Generated from AWS's published Smithy model for AWS CloudFormation. 5 operation(s).
/// </summary>
public sealed class AmazonCloudformationClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCloudformationClient(HttpClient httpClient, AmazonCloudformationClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCloudformationClient/2010-05-15 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2010-05-15"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CLOUDFORMATION_LOG"),
            "AmazonCloudformationClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Changesets Changesets => field ??= new Changesets(_rawClient, _server, _auth);

    public GeneratedTemplate GeneratedTemplate => field ??= new GeneratedTemplate(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public ResourceScan ResourceScan => field ??= new ResourceScan(_rawClient, _server, _auth);

    public Resources Resources => field ??= new Resources(_rawClient, _server, _auth);

    public StackInstanceApi StackInstanceApi => field ??= new StackInstanceApi(_rawClient, _server, _auth);

    public StackRefactor StackRefactor => field ??= new StackRefactor(_rawClient, _server, _auth);

    public StackSetApi StackSetApi => field ??= new StackSetApi(_rawClient, _server, _auth);

    public StackSetOperationApi StackSetOperationApi => field ??= new StackSetOperationApi(_rawClient, _server, _auth);

    public Stacks Stacks => field ??= new Stacks(_rawClient, _server, _auth);

    public Templates Templates => field ??= new Templates(_rawClient, _server, _auth);

    public TypeApi TypeApi => field ??= new TypeApi(_rawClient, _server, _auth);
}
