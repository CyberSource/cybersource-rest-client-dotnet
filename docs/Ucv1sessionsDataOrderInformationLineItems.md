# CyberSource.Model.Ucv1sessionsDataOrderInformationLineItems
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ProductCode** | **string** | Code identifying the product. | [optional] 
**ProductName** | **string** | Name of the product. | [optional] 
**ProductSku** | **string** | Stock Keeping Unit identifier | [optional] 
**Quantity** | **int?** | Quantity of the product | [optional] 
**UnitPrice** | **string** | Price per unit | [optional] 
**UnitOfMeasure** | **string** | Unit of measure (e.g. EA, KG, LB) | [optional] 
**TotalAmount** | **string** | Total amount for the line item | [optional] 
**TaxRate** | **string** | The tax rate of an item. Maximum of 2 decimal places. Valid range is 0 or 0.01 to 99.99.  | [optional] 
**ShippingCountryCode** | **string** | Country where item will be shipped | [optional] 
**TaxAmount** | **string** | Tax amount applied | [optional] 
**TaxAppliedAfterDiscount** | **string** | Indicates if tax applied after discount | [optional] 
**TaxStatusIndicator** | **string** | Tax status indicator | [optional] 
**TaxTypeCode** | **string** | Tax type code | [optional] 
**AmountIncludesTax** | **bool?** | Indicates if amount includes tax | [optional] 
**TypeOfSupply** | **string** | Type of supply | [optional] 
**CommodityCode** | **string** | Commodity code | [optional] 
**DiscountAmount** | **string** | Discount amount applied | [optional] 
**DiscountApplied** | **bool?** | Indicates if discount applied | [optional] 
**DiscountRate** | **string** | Discount rate applied | [optional] 
**InvoiceNumber** | **string** | Invoice number for the line item | [optional] 
**TaxDetails** | [**Upv1capturecontextsDataOrderInformationTaxDetails**](Upv1capturecontextsDataOrderInformationTaxDetails.md) |  | [optional] 
**FulfillmentType** | **string** | Fulfillment type | [optional] 
**Weight** | **string** | Weight of the product | [optional] 
**WeightIdentifier** | **string** | Weight identifier | [optional] 
**WeightUnit** | **string** | Unit of weight of the product | [optional] 
**ReferenceDataCode** | **string** | Reference data code | [optional] 
**ReferenceDataNumber** | **string** | Reference data number | [optional] 
**UnitTaxAmount** | **string** | Unit tax amount | [optional] 
**ProductDescription** | **string** | Description of the product | [optional] 
**GiftCardCurrency** | **string** | Gift card currency | [optional] 
**ShippingDestinationTypes** | **string** | Shipping destination types | [optional] 
**ShippingPreference** | **string** | Optional field that specifies how the shipping address is handled during PayPal checkout.  Possible values (case-sensitive): - &#x60;GET_FROM_FILE&#x60;: Uses the shipping address available from the customer&#39;s PayPal account. - &#x60;SET_PROVIDED_ADDRESS&#x60;: Uses the shipping address supplied in the &#x60;shipTo&#x60; object. The customer cannot change this address during PayPal checkout. A &#x60;shipTo&#x60; address must be provided when using this value; otherwise, PayPal will not be presented as an available payment option within Unified Checkout. - &#x60;NO_SHIPPING&#x60;: No shipping address is required. Use this value for transactions such as digital goods or services.  **Default behavior**  If &#x60;shippingPreference&#x60; is omitted: - If &#x60;requestShipping&#x60; &#x3D; &#x60;false&#x60;, Unified Checkout uses &#x60;NO_SHIPPING&#x60;. - If &#x60;requestShipping&#x60; is &#x60;true&#x60; and a &#x60;shipTo&#x60; address is provided, Unified Checkout uses &#x60;SET_PROVIDED_ADDRESS&#x60;. - If &#x60;requestShipping&#x60; is &#x60;true&#x60; and no &#x60;shipTo&#x60; address is provided, Unified Checkout uses &#x60;GET_FROM_FILE&#x60;.  | [optional] 
**Gift** | **bool?** | Indicates if item is a gift | [optional] 
**Passenger** | [**Upv1capturecontextsDataOrderInformationPassenger**](Upv1capturecontextsDataOrderInformationPassenger.md) |  | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

