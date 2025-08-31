namespace siparisYonetim.DTOs
{
    public class OrderCreateDto
    {
        public string CustomerName { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }
}
