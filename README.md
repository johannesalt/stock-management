# Getting started

The application is built with `.NET 10`, `Bootstrap`, `Blazor` and `sqlite`. Please make sure that `.NET 10` is installed. The `sqlite` database will be created on first start.

To start the project, please run the following command in the command line or powershell:

```cmd
dotnet run --project .\StockManagement\StockManagement.csproj
```

By default the web server listens on port 5002: [http://localhost:5002/](http://localhost:5002/)

# Orders

## Add Orders

Orders can be added to the warehouse management system in the Web UI or through a JSON file import. To import orders from file system, place a JSON file in below format, into the `orders` directory of the application.

```json
[
  {
    "completeDeliveryRequired": false,
    "customerName": "Klinkhammer Intralogistics GmbH",
    "items": [
      {
        "itemNumber": 1,
        "materialName": "KlinkVISION",
        "quantity": 20.0
      }
    ],
    "priority": "High"
  }
]
```

Successfully imported files will be deleted. Files that cannot be imported will remain in the `orders` directory. Customers and materials that do not exists, will be created during import.

## Cancel an order

Orders can be canceled in the Web UI. If an order is canceled, the status of the Stock Keeping Unit allocation will be set to `deleted`.

## Complete an order

Orders can be marked as delivered in the Web UI. Delivered orders will not be processed further.

## Workflow

Orders are initially created with the status `Created`. A background service then retrieves the oldest, unprocessed, prioritized order and begins to allocate the material. 

If the system successfully allocates material for each order item, it adds the `Allocated` flag. 

If material allocation is unsuccessful for any order item, it adds the `Insufficient` flag. 

Additionally, the `Processed` flag is added to prevent re-processing.

# Stock Keeping Unit (SKU)

## Add Stock Keeping Units

Stock Keeping Units can be added in the Web UI.

## Workflow

If a Stock Keeping Unit (SKU) is added to the system, the system removes the flag `Processed` for all orders associated with the material of the new stock keeping unit.

If the quantity changes or the SKU get unlocked, the system removes the flag `Processed` and adds `ReprocessingRequired` to enforce reprocessing.

If the quantity decreased or the SKU get locked, the system removes the flag `Processed` and adds `MaterialCheckRequired`.

# Audit Log

The system tracks what data changed and when in the audit log. The [audit log](http://localhost:5002/logs) is accessible from the UI.
