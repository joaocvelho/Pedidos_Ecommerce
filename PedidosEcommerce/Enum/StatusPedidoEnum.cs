using System.Text.Json.Serialization;

namespace PedidosEcommerce.Enum
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum StatusPedidoEnum
    {
        Criado,
        Pago,
        Cancelado  
    }
}
