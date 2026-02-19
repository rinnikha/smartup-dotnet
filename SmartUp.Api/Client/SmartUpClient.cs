using Microsoft.Extensions.Logging;
using SmartUp.Api.Services.Documents;
using SmartUp.Api.Services.Equipment;
using SmartUp.Api.Services.Finance;
using SmartUp.Api.Services.Others;
using SmartUp.Api.Services.References;
using SmartUp.Api.Services.Warehouse;

namespace SmartUp.Api.Client;

public class SmartUpClient : IDisposable
{
    private readonly ApiClient _apiClient;

    // Documents
    public OrderService Orders { get; }
    public SaleReturnService SaleReturns { get; }
    public VisitService Visits { get; }

    // Warehouse
    public CrossOrgMovementService CrossOrgMovements { get; }
    public InternalMovementService InternalMovements { get; }
    public StocktakingService Stocktakings { get; }
    public WriteOffService WriteOffs { get; }
    public ReturnToSuppliersService ReturnToSuppliers { get; }
    public ReceiptsService Receipts { get; }
    public PurchaseService Purchases { get; }
    public LogisticsService Logistics { get; }

    // Finance
    public CashinService Cashins { get; }
    public CashOperationsService CashOperations { get; }
    public BankOperationsService BankOperations { get; }

    // Equipment
    public EquipmentMovementService EquipmentMovements { get; }
    public EquipmentRequestService EquipmentRequests { get; }

    // References
    public InventoryService Inventories { get; }
    public ServiceReferenceService Services { get; }
    public ProductGroupService ProductGroups { get; }
    public PriceTypeService PriceTypes { get; }
    public InventoryPriceService InventoryPrices { get; }
    public ProducerService Producers { get; }
    public LegalPersonService LegalPersons { get; }
    public NaturalPersonService NaturalPersons { get; }
    public PersonGroupService PersonGroups { get; }
    public WorkspaceService Workspaces { get; }
    public ContractService Contracts { get; }
    public ReturnReasonService ReturnReasons { get; }

    // Others
    public BalanceService Balances { get; }

    public SmartUpClient(SmartUpConfig config, ILogger<ApiClient>? logger = null)
    {
        _apiClient = new ApiClient(config, logger);

        Orders = new OrderService(_apiClient);
        SaleReturns = new SaleReturnService(_apiClient);
        Visits = new VisitService(_apiClient);

        CrossOrgMovements = new CrossOrgMovementService(_apiClient);
        InternalMovements = new InternalMovementService(_apiClient);
        Stocktakings = new StocktakingService(_apiClient);
        WriteOffs = new WriteOffService(_apiClient);
        ReturnToSuppliers = new ReturnToSuppliersService(_apiClient);
        Receipts = new ReceiptsService(_apiClient);
        Purchases = new PurchaseService(_apiClient);
        Logistics = new LogisticsService(_apiClient);

        Cashins = new CashinService(_apiClient);
        CashOperations = new CashOperationsService(_apiClient);
        BankOperations = new BankOperationsService(_apiClient);

        EquipmentMovements = new EquipmentMovementService(_apiClient);
        EquipmentRequests = new EquipmentRequestService(_apiClient);

        Inventories = new InventoryService(_apiClient);
        Services = new ServiceReferenceService(_apiClient);
        ProductGroups = new ProductGroupService(_apiClient);
        PriceTypes = new PriceTypeService(_apiClient);
        InventoryPrices = new InventoryPriceService(_apiClient);
        Producers = new ProducerService(_apiClient);
        LegalPersons = new LegalPersonService(_apiClient);
        NaturalPersons = new NaturalPersonService(_apiClient);
        PersonGroups = new PersonGroupService(_apiClient);
        Workspaces = new WorkspaceService(_apiClient);
        Contracts = new ContractService(_apiClient);
        ReturnReasons = new ReturnReasonService(_apiClient);

        Balances = new BalanceService(_apiClient);
    }

    public void Dispose() => _apiClient.Dispose();
}