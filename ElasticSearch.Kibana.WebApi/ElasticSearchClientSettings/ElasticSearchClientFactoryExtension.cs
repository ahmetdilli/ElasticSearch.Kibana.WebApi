using Elastic.Clients.Elasticsearch;

namespace ElasticSearch.Kibana.WebApi.ElasticSearchClientExtension
{
    public static class ElasticSearchClientFactoryExtension
    {
        public static IServiceCollection AddElasticSearchClient(this IServiceCollection services, string elasticSearchUrl)
        {
            var settings = new ElasticsearchClientSettings(new Uri(elasticSearchUrl));
            settings.DefaultIndex("products");
            var elasticClient = new ElasticsearchClient(settings);

            services.AddSingleton(elasticClient);

            return services;
        }
    }
}
