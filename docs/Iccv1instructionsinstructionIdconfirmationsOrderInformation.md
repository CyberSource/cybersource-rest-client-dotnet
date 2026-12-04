# CyberSource.Model.Iccv1instructionsinstructionIdconfirmationsOrderInformation
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**OrderId** | **string** | (Optional) Unique identifier for the order. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**OrderStatus** | **string** | (Optional) Status of the order. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**OrderDate** | **string** | (Optional) Order date (UTC time in Epoch format). Ignored for purchase intents created with Credentials for instruction. | [optional] 
**ExpectedDeliveryDate** | **string** | (Optional) Expected delivery date for the order (UTC time in Epoch format). Ignored for purchase intents created with Credentials for instruction. | [optional] 
**AmountDetail** | [**IccAmountDetail**](IccAmountDetail.md) |  | 
**ShipTo** | [**Iccv1instructionsinstructionIdcredentialsOrderInformationShipTo**](Iccv1instructionsinstructionIdcredentialsOrderInformationShipTo.md) |  | [optional] 
**ShippingDetails** | [**IccShippingDetails**](IccShippingDetails.md) |  | [optional] 
**TrackingId** | **string** | (Optional) Tracking ID for the shipment. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**Carrier** | **string** | (Optional) Shipping carrier or provider. Ignored for purchase intents created with Credentials for instruction. | [optional] 
**LineItems** | [**List&lt;Iccv1instructionsinstructionIdcredentialsOrderInformationLineItems&gt;**](Iccv1instructionsinstructionIdcredentialsOrderInformationLineItems.md) | (Optional) Ignored for purchase intents created with Credentials for instruction. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

