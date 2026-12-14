namespace GlobalErp.Domain.Enums;

public enum FieldDataType
{
    Text = 1, TextArea = 2, Number = 3, Decimal = 4, Date = 5, DateTime = 6,
    Dropdown = 7, MultiSelect = 8, Checkbox = 9, Radio = 10, FileUpload = 11,
    ImageUpload = 12, Signature = 13, Email = 14, Phone = 15, Currency = 16,
    Percentage = 17, AutoNumber = 18, Barcode = 19, QrCode = 20, RichText = 21,
    Lookup = 22, Calculated = 23
}

public enum FormScope
{
    Global = 1, Industry = 2, Company = 3
}

public enum ModuleCode
{
    Organization = 1, Finance = 2, Tax = 3, HR = 4, CRM = 5, Procurement = 6,
    Inventory = 7, WMS = 8, Packaging = 9, Production = 10, Pricing = 11,
    Sales = 12, Workflow = 13, Notifications = 14, AI = 15, Analytics = 16,
    Budget = 17, Security = 18, Audit = 19, Settings = 20, Metadata = 21,
    IndustryOps = 22
}

public enum IndustryCode
{
    AutomotiveTyreGarage = 1, Bakery = 2, Footwear = 3, FreshFood = 4,
    Catering = 5, Restaurant = 6, Hotel = 7, Laundry = 8, SoftwareIT = 9,
    WaterManufacturing = 10, IceCream = 11, PackagingMaterials = 12,
    RiceMill = 13, OilManufacturing = 14, SpicesMasala = 15,
    DentalClinic = 16, EyeClinic = 17, MultiSpecialityHospital = 18,
    SalonSpa = 19, Custom = 99
}

public enum AccountType { Asset = 1, Liability = 2, Equity = 3, Revenue = 4, Expense = 5, Contra = 6 }
public enum JournalStatus { Draft = 1, Posted = 2, Reversed = 3 }
public enum DocumentStatus { Draft = 1, Submitted = 2, Approved = 3, Rejected = 4, Cancelled = 5, Closed = 6 }
public enum StockMovementType { Receipt = 1, Issue = 2, Transfer = 3, Adjustment = 4, Reservation = 5, Return = 6, Quarantine = 7 }
public enum InventoryItemType { RawMaterial = 1, SemiFinished = 2, FinishedGood = 3, Consumable = 4, Packaging = 5, SparePart = 6, Accessory = 7, Tool = 8, ByProduct = 9, CustomerOwned = 10 }
public enum LeadStatus { New = 1, Assigned = 2, Qualified = 3, Proposal = 4, Won = 5, Lost = 6 }
public enum WorkflowActionType { Submit = 1, Approve = 2, Reject = 3, Delegate = 4, Escalate = 5, Resubmit = 6 }
public enum NotificationChannel { InApp = 1, Email = 2, Sms = 3, Push = 4, WhatsApp = 5 }
public enum BudgetPeriodType { Annual = 1, Quarterly = 2, Monthly = 3, Custom = 4 }
public enum PermissionLevel { None = 0, View = 1, Create = 2, Edit = 3, Delete = 4, Approve = 5, Admin = 6 }
