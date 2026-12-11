using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AbySalto.Mid.Application.Abstractions.Catalog;
using AbySalto.Mid.Application.Exceptions;
using AbySalto.Mid.Application.Products.Dtos;
using Microsoft.Extensions.Logging;
using Polly;

namespace AbySalto.Mid.Infrastructure.ExternalServices.DummyJson;

/// <summary>
/// <see cref="IProductCatalog"/> backed by https://dummyjson.com. Registered as a typed HttpClient with the
/// standard resilience pipeline (timeouts, retries on transient errors, circuit breaker).
/// </summary>
internal sealed class DummyJsonProductCatalog(HttpClient httpClient, ILogger<DummyJsonProductCatalog> logger)
    : IProductCatalog
{
    public async Task<CatalogPage> GetProductsAsync(CatalogQuery query, CancellationToken cancellationToken = default)
    {
        var url = string.Create(CultureInfo.InvariantCulture, $"products?limit={query.Limit}&skip={query.Skip}");
        if (!string.IsNullOrWhiteSpace(query.SortBy))
        {
            var order = query.Order == SortOrder.Desc ? "desc" : "asc";
            url += $"&sortBy={Uri.EscapeDataString(query.SortBy)}&order={order}";
        }

        var list = await SendAsync<DummyJsonProductList>(url, notFoundMessage: null, cancellationToken);

        return new CatalogPage(
            (list.Products ?? []).Select(p => p.ToDto()).ToList(),
            list.Total,
            list.Skip,
            list.Limit);
    }

    public async Task<ProductDto> GetProductAsync(int id, CancellationToken cancellationToken = default)
    {
        // DummyJSON ids are positive; skip the round trip for anything else.
        if (id <= 0)
            throw new NotFoundException($"Product {id} was not found.");

        var product = await SendAsync<DummyJsonProduct>(
            $"products/{id}", notFoundMessage: $"Product {id} was not found.", cancellationToken);

        return product.ToDto();
    }

    private async Task<T> SendAsync<T>(string url, string? notFoundMessage, CancellationToken cancellationToken)
    {
        logger.LogDebug("DummyJSON GET {Url}", url);

        try
        {
            using var response = await httpClient.GetAsync(url, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound && notFoundMessage is not null)
                throw new NotFoundException(notFoundMessage);

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalServiceException(
                    $"Product catalog returned {(int)response.StatusCode} {response.ReasonPhrase}.");
            }

            return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
                ?? throw new ExternalServiceException("Product catalog returned an empty response.");
        }
        catch (Exception ex) when (IsTransportFailure(ex, cancellationToken))
        {
            throw new ExternalServiceException("Product catalog is currently unavailable.", ex);
        }
        catch (JsonException ex)
        {
            throw new ExternalServiceException("Product catalog returned an invalid response.", ex);
        }
    }

    /// <summary>
    /// Network errors, timeouts (ours or the resilience pipeline's) and an open circuit. A cancellation
    /// requested by the caller is not a failure and propagates unchanged.
    /// </summary>
    private static bool IsTransportFailure(Exception ex, CancellationToken cancellationToken) => ex switch
    {
        HttpRequestException => true,
        ExecutionRejectedException => true, // TimeoutRejectedException, BrokenCircuitException
        OperationCanceledException => !cancellationToken.IsCancellationRequested,
        _ => false,
    };
}
