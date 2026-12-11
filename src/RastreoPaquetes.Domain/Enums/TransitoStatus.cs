namespace RastreoPaquetes.Domain.Enums;

public enum TransitoStatus
{
    Registered = 1,
    InTransit = 2,
    OutForDelivery = 3,
    DeliveryFailed = 4,
    Delivered = 5,
    Returned = 6,
}