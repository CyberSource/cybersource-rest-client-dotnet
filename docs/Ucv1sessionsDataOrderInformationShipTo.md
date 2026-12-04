# CyberSource.Model.Ucv1sessionsDataOrderInformationShipTo
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Address1** | **string** | First line of the shipping address.  | [optional] 
**Address2** | **string** | Second line of the shipping address.  | [optional] 
**Address3** | **string** | Third line of the shipping address.  | [optional] 
**Address4** | **string** | Fourth line of the shipping address. | [optional] 
**AdministrativeArea** | **string** | State or province of the shipping address.  Use the [State, Province, and Territory Codes for the United States and Canada](https://developer.cybersource.com/library/documentation/sbc/quickref/states_and_provinces.pdf)  | [optional] 
**BuildingNumber** | **string** | Building number in the street address.  | [optional] 
**Country** | **string** | Country of the shipping address.  Use the two-character [ISO Standard Country Codes.](http://apps.cybersource.com/library/documentation/sbc/quickref/countries_alpha_list.pdf)  | [optional] 
**District** | **string** | Neighborhood, community, or region within a city or municipality. | [optional] 
**Locality** | **string** | City of the shipping address.  | [optional] 
**PostalCode** | **string** | Postal code for the shipping address. The postal code must consist of 5 to 9 digits.  | [optional] 
**FirstName** | **string** | First name of the recipient | [optional] 
**LastName** | **string** | Last name of the recipient. | [optional] 
**Email** | **string** | Email of the recipient. | [optional] 
**Method** | **string** | Shipping method for the product. Possible values: - lowcost: Lowest-cost service - sameday: Courier or same-day service - oneday: Next-day or overnight service - twoday: Two-day service - threeday: Three-day service - pickup: Store pick-up - other: Other shipping method - none: No shipping method because product is a service or subscription&lt;br&gt;&lt;br&gt;  Required for American Express SafeKey (U.S.).&lt;br&gt;&lt;br&gt;  Optional field.  | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

