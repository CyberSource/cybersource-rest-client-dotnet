# CyberSource.Model.Ucv1sessionsDataOrderInformationShippingDetails
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ShippingMethod** | **string** | Shipping method for the product. Possible values:   - &#x60;lowcost&#x60;: Lowest-cost service  - &#x60;sameday&#x60;: Courier or same-day service  - &#x60;oneday&#x60;: Next-day or overnight service  - &#x60;twoday&#x60;: Two-day service  - &#x60;threeday&#x60;: Three-day service  - &#x60;pickup&#x60;: Store pick-up  - &#x60;other&#x60;: Other shipping method  - &#x60;none&#x60;: No shipping method because product is a service or subscription  | [optional] 
**ShipFromPostalCode** | **string** | Postal code for the address from which the goods are shipped, which is used to establish nexus.  The default is the postal code associated with your CyberSource account.  The postal code must consist of 5 to 9 digits.  When the billing country is the U.S., the 9-digit postal code must follow this format:  &#x60;[5 digits][dash][4 digits]&#x60;  Example 12345-6789  When the billing country is Canada, the 6-digit postal code must follow this format:  &#x60;[alpha][numeric][alpha][space] [numeric][alpha][numeric]&#x60;  Example A1B 2C3  This field is frequently used for Level II and Level III transactions.  | [optional] 
**ShippingPreference** | **string** | Optional field that specifies how the shipping address is handled during PayPal checkout.  Possible values (case-sensitive): - &#x60;GET_FROM_FILE&#x60;: Uses the shipping address available from the customer&#39;s PayPal account. - &#x60;SET_PROVIDED_ADDRESS&#x60;: Uses the shipping address supplied in the &#x60;shipTo&#x60; object. The customer cannot change this address during PayPal checkout. A &#x60;shipTo&#x60; address must be provided when using this value; otherwise, PayPal will not be presented as an available payment option within Unified Checkout. - &#x60;NO_SHIPPING&#x60;: No shipping address is required. Use this value for transactions such as digital goods or services.  **Default behavior**  If &#x60;shippingPreference&#x60; is omitted: - If &#x60;requestShipping&#x60; &#x3D; &#x60;false&#x60;, Unified Checkout uses &#x60;NO_SHIPPING&#x60;. - If &#x60;requestShipping&#x60; is &#x60;true&#x60; and a &#x60;shipTo&#x60; address is provided, Unified Checkout uses &#x60;SET_PROVIDED_ADDRESS&#x60;. - If &#x60;requestShipping&#x60; is &#x60;true&#x60; and no &#x60;shipTo&#x60; address is provided, Unified Checkout uses &#x60;GET_FROM_FILE&#x60;.  | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

