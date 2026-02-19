using SmartUp.Api.Client;
using SmartUp.Api.Models.Documents;
using SmartUp.Api.Models.References;

// ── Configure ─────────────────────────────────────────────────────────────────

var config = new SmartUpConfig
{
    Username = "admin@armedone",
    Password = "GZhLyYvn2XfUddd",
    FilialId = "18327200",
    Debug = true
};

using var client = new SmartUpClient(config);

// ── Get orders for the last week ──────────────────────────────────────────

var ordersResult = await client.Orders.GetAsync(new OrderGetFilter
{
    BeginDealDate = new DateTime(2026, 2, 1),
    EndDealDate = new DateTime(2026, 2, 16)
});

Console.WriteLine($"Fetched {ordersResult.Items.Count} orders.");

// ── Post a new order ────────────────────────────────────────────────────────

var postResult = await client.Orders.PostAsync(new OrderPostRequest
{
    Order =
    [
        new Order
        {
            FilialCode = "100",
            DealTime = new DateTime(2026, 2, 15, 0, 0, 0),
            DeliveryDate = new DateTime(2026, 2, 16),
            Status = OrderStatus.New,
            RoomCode = "100",
            RobotCode = "100",
            SalesManagerCode = "100",
            PersonCode = "100",
            CurrencyCode = "860",
            SelfShipment = "N",
            OrderProducts =
            [
                new OrderProduct
                {
                    ProductCode = "100",
                    InventoryKind = "G",
                    OrderQuant = "10",
                    PriceTypeCode = "777",
                    WarehouseCode = "100"
                }
            ]
        }
    ]
});

Console.WriteLine($"Post successes: {postResult?.Successes?.Count ?? 0}");
Console.WriteLine($"Post errors: {postResult?.Errors?.Count ?? 0}");

// ── Get inventories ────────────────────────────────────────────────────────

var inventories = await client.Inventories.GetAsync(new InventoryGetFilter
{
    BeginModifiedOn = "01.02.2026"
});

Console.WriteLine($"Fetched {inventories.Items.Count} inventory items.");

// ── Get inventory balance ──────────────────────────────────────────────────

var balance = await client.Balances.GetInventoryBalanceAsync(
    new SmartUp.Api.Models.Others.InventoryBalanceGetFilter
    {
        FilialCode = "100",
        BeginDate = new DateTime(2026, 2, 1),
        EndDate = new DateTime(2026, 2, 15)
    });

Console.WriteLine($"Balance items: {balance.Items.Count}");