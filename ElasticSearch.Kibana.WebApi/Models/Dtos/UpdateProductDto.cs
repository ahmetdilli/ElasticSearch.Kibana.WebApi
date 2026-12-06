namespace ElasticSearch.Kibana.WebApi.Models.Dtos
{
    public class UpdateProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; }
        public UpdateProductDto(Guid id, string name, decimal price, int stock, string description)
        {
            Id = id;
            Name = name;
            Price = price;
            Stock = stock;
            Description = description;
        }
    }
}
