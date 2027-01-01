# BigCommerceNET

BigCommerceNET is a .NET library for reading and updating the data of a BigCommerce store: products and their variants, categories, orders, brands and store details.

It started from BigCommerceAccess, a generic NuGet library that has been deprecated. This project refactors it for current .NET, with `HttpClient` and asynchronous calls.

[NuGet package](https://www.nuget.org/packages/BigCommerceNET) | [Source code](https://github.com/OnInitiative-com/BigCommerceNET) | [License](https://github.com/OnInitiative-com/BigCommerceNET/blob/master/license.txt)

## Table of Contents

- [What's New](#whats-new)
- [Requirements](#requirements)
- [Installation](#installation)
- [Features](#features)
- [Usage](#usage)
- [Good to Know](#good-to-know)
- [Test Project](#test-project)
- [Contributing](#contributing)
- [License](#license)

## What's New

### 0.11.6

- A request that BigCommerce refuses throws an `HttpRequestException` with the status code and a clear message, for example "BigCommerce answered 401 Unauthorized to /v3/catalog/categories. Check the store hash and the access token." Before, a refusal often ended in "Object reference not set to an instance of an object", in an empty list, or, for an update, in no error at all.
- When BigCommerce answers 429 Too Many Requests, the library waits until the quota refreshes and sends the request again.
- An empty answer in the middle of a list of products or categories throws an exception. Before, the list simply ended there.

### 0.11.5

- Targets .NET 11.0.
- Fixed: `GetCategories` and `GetCategoriesAsync` return all categories of a store. Before, a store with more than 50 categories got only the first 50.
- Updated dependencies: Newtonsoft.Json 13.0.4, ServiceStack.Text 10.6.0 and System.Configuration.ConfigurationManager 11.0.1. System.Data.DataSetExtensions and System.Runtime.CompilerServices.Unsafe are no longer needed, because .NET includes them.
- A failed request is tried once more, in Debug and in Release builds alike. This is how 0.11.4 already worked.
- No public class or method has changed.

### Versions

| Version | .NET |
|---|---|
| 0.11.5 and 0.11.6 | .NET 11.0 |
| 0.11.4 | .NET 9.0 |
| 0.11.1 to 0.11.3 | .NET 8.0 |

## Requirements

- .NET 11.0. For .NET 9.0 or .NET 10.0 use version 0.11.4, for .NET 8.0 version 0.11.3.
- The credentials of a BigCommerce API account: store hash, client ID, client secret and access token. You create the account in the control panel of your store.

## Installation

```bash
dotnet add package BigCommerceNET
```

## Features

| Service | What it does |
|---|---|
| Products | Reads all products with their variants and images, and optionally brand names and the weight unit. Updates the stock level of products and variants. |
| Categories | Reads the store's categories. |
| Orders | Reads the orders changed between two dates, with their products, coupons and shipping addresses. |
| Store | Reads the store's name, domain and secure address. |

- Every read and update is available as a normal and as an asynchronous method, except the store details, which have only the normal one.
- Works with V3 credentials (store hash and access token) and with the older V2 credentials (user name and API key).

## Usage

```csharp
using BigCommerceNET;
using BigCommerceNET.Models.Category;
using BigCommerceNET.Models.Configuration;
using BigCommerceNET.Models.Product;

var factory = new BigCommerceFactory();
var config = new BigCommerceConfig("store-hash", "client-id", "client-secret", "access-token");

// All products, with brand names and the weight unit
var productsService = factory.CreateProductsService(config);
List<BigCommerceProduct> products = await productsService.GetProductsAsync(CancellationToken.None, true);

// Categories
var categoriesService = factory.CreateCategoriesService(config);
List<BigCommerceCategory> categories = await categoriesService.GetCategoriesAsync(CancellationToken.None);

// Orders of the last seven days
var ordersService = factory.CreateOrdersService(config);
var orders = await ordersService.GetOrdersAsync(DateTime.UtcNow.AddDays(-7), DateTime.UtcNow, CancellationToken.None);

// The store's name and address
Console.WriteLine($"{productsService.GetStoreName()}: {productsService.GetStoreSafeURL()}");
```

Keep your credentials out of your source code, for example in user secrets or environment variables.

## Good to Know

- **Large stores:** products, categories and orders are read page by page, up to 250 at a time, and returned together.
- **Rate limits:** the library reads BigCommerce's rate limit headers and waits when few calls are left.
- **Too many requests:** the library waits as long as BigCommerce asks for, up to five times.
- **Failed requests:** after a server error or a broken connection, the library waits 5 seconds and tries once more, then it throws an exception.
- **Refused requests:** a refusal such as 401 or 403 is not repeated. Catch `HttpRequestException` and read its `StatusCode`.

## Test Project

The `TestProject` folder holds a small console application that lists the categories and products of a store. Replace the placeholders in `BigCommerceStoreAccess.cs` with your own credentials to run it, and do not commit them.

## Contributing

We welcome contributions! If you find an issue or have a feature request, please open an issue or submit a pull request.

## License

This project is licensed under the [BSD-3-Clause license](https://github.com/OnInitiative-com/BigCommerceNET/blob/master/license.txt).
