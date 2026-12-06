using System.Net.Http;
using AmazonAthena.Api;
using AmazonAthena.Core;
using AmazonAthena.Core.Configuration;
using AmazonAthena.Core.Logging;
using AmazonAthena.Core.Models;

namespace AmazonAthena;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Athena. 4 operation(s).
/// </summary>
public sealed class AmazonAthenaClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonAthenaClient(HttpClient httpClient, AmazonAthenaClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonAthenaClient/2017-05-18 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-05-18"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_ATHENA_LOG"),
            "AmazonAthenaClient",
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

    public CalculationExecution CalculationExecution => field ??= new CalculationExecution(_rawClient, _server, _auth);

    public CapacityReservationApi CapacityReservationApi =>
        field ??= new CapacityReservationApi(_rawClient, _server, _auth);

    public DataCatalogs DataCatalogs => field ??= new DataCatalogs(_rawClient, _server, _auth);

    public Databases Databases => field ??= new Databases(_rawClient, _server, _auth);

    public NamedQueries NamedQueries => field ??= new NamedQueries(_rawClient, _server, _auth);

    public Notebook Notebook => field ??= new Notebook(_rawClient, _server, _auth);

    public NotebookMetadataApi NotebookMetadataApi => field ??= new NotebookMetadataApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public PreparedStatements PreparedStatements => field ??= new PreparedStatements(_rawClient, _server, _auth);

    public QueryExecutions QueryExecutions => field ??= new QueryExecutions(_rawClient, _server, _auth);

    public Session Session => field ??= new Session(_rawClient, _server, _auth);

    public SystemTableConfiguration SystemTableConfiguration =>
        field ??= new SystemTableConfiguration(_rawClient, _server, _auth);

    public TableMetadataApi TableMetadataApi => field ??= new TableMetadataApi(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public WorkGroups WorkGroups => field ??= new WorkGroups(_rawClient, _server, _auth);
}
