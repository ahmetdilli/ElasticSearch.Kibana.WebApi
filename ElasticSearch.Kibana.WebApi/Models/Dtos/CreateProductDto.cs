namespace ElasticSearch.Kibana.WebApi.Models.Dtos
{
    public class CreateProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; }
        public CreateProductDto(string name, decimal price, int stock, string description)
        {
            Name = name;
            Price = price;
            Stock = stock;
            Description = description;
        }
    }
}
