using Bogus;
using Elastic.Clients.Elasticsearch;
using Elastic.Esql.QueryModel.Commands;
using ElasticSearch.Kibana.WebApi.Models;
using ElasticSearch.Kibana.WebApi.Models.Dtos;

namespace ElasticSearch.Kibana.WebApi.Services
{
    //Ürün verilerini yönetmek için bir servis sınıfı oluşturuyoruz
    public class ProductDataService
    {
        private readonly ElasticsearchClient _elasticsearchClient;

        public ProductDataService(ElasticsearchClient elasticsearchClient)
        {
            _elasticsearchClient = elasticsearchClient;
            _elasticsearchClient.IndexAsync<Product>(new Product(), "products").GetAwaiter().GetResult(); // Replace with your index name
        }

        //Ürünleri almak için bir metot ekleyelim. SearchRequest kullanarak ürünleri Elasticsearch'ten alıyoruz ve name alanına göre azalan sırada sıralıyoruz
        public async Task<List<Product>> GetProductsAsync()
        {
            SearchRequest searchRequest = new("products")
            {
                Size = 100,
                Sort = new List<SortOptions>
                {
                  new SortOptions
                  {
                      Field = new FieldSort
                      {
                          Field = new Field("name.keyword"),
                          Order = SortOrder.Desc
                      }
                  }
                }
            };

            var searchResponse = await _elasticsearchClient.SearchAsync<Product>(searchRequest);

            if (!searchResponse.IsValidResponse)
            {
                throw new Exception($"Elasticsearch query failed: hata kodu gelecek");
            }

            return searchResponse.Documents.ToList();
        }
        //Ürün ekleme işlemi için bir metot ekleyelim
        public async Task<string> CreateProductAsync(Product product)
        {
            CreateRequest<Product> createRequest = new (product, product.Id.ToString()) // Replace with your index name
            {
                Document = product
            };

            var indexResponse = await _elasticsearchClient.CreateAsync(createRequest);

            if (!indexResponse.IsValidResponse)
            {
                throw new Exception($"Elasticsearch indexing failed: hata kodu gelecek");
            }

            return indexResponse.Id;
        }
        //Güncelleme işlemi için bir metot ekleyelim
        public async Task<string> UpdateProductAsync(UpdateProductDto request)
        {
            UpdateRequest<Product, UpdateProductDto> updateRequest = new("products", request.Id.ToString()) // Replace with your index name
            {
                Doc = request
            };

            UpdateResponse<Product> indexResponse = await _elasticsearchClient.UpdateAsync(updateRequest);

            if (!indexResponse.IsValidResponse)
            {
                throw new Exception($"Elasticsearch indexing failed: hata kodu gelecek");
            }

            return indexResponse.ToString();
        }

        //Silme işlemi için bir metot ekleyelim
        public async Task<string> DeleteProductAsync(Guid id)
        {
            DeleteResponse indexResponse = await _elasticsearchClient.DeleteAsync("products", id);

            if (!indexResponse.IsValidResponse)
            {
                throw new Exception($"Elasticsearch indexing failed: hata kodu gelecek");
            }

            return "Product deleted successfully";
        }
        //Faker kütüphanesini kullanarak sahte ürün verileri oluşturma işlemi için bir metot ekleyelim
        public async Task<string> FakerCreateProductAsync(int fakerDataCount)
        {
            try
            {
                for (int i = 0; i < fakerDataCount; i++)
                {
                    var fakerData = new Faker<Product>()
                        .RuleFor(p => p.Id, f => Guid.NewGuid())
                        .RuleFor(p => p.Name, f => f.Commerce.ProductName())
                        .RuleFor(p => p.Price, f => decimal.Parse(f.Commerce.Price()))
                        .RuleFor(p => p.Stock, f => f.Random.Int(1, 100))
                        .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
                        .Generate();

                    CreateRequest<Product> createRequest = new(fakerData, fakerData.Id.ToString()) // Replace with your index name
                    {
                        Document = fakerData
                    };

                    var indexResponse = await _elasticsearchClient.CreateAsync(createRequest);

                    if (!indexResponse.IsValidResponse)
                    {
                        throw new Exception($"Elasticsearch indexing failed: hata kodu gelecek");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata alan kayıt deyayı: {ex}");
            }

            return $"Faker {fakerDataCount} count Product Created successfully";
        }
    }
}
