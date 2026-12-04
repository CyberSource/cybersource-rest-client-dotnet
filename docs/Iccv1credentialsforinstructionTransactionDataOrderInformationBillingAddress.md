# CyberSource.Model.Iccv1credentialsforinstructionTransactionDataOrderInformationBillingAddress
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AddressId** | **string** | (Conditional) Reference identifier of the address. Optional when address fields are provided directly. | [optional] 
**Name** | **string** | (Optional) Name of the business, community, or care-of name on the billing address. | [optional] 
**Address1** | **string** | (Optional) Address line 1. | [optional] 
**Address2** | **string** | (Optional) Address line 2. | [optional] 
**Address3** | **string** | (Optional) Address line 3. | [optional] 
**Locality** | **string** | (Optional) City of the billing address. | [optional] 
**AdministrativeArea** | **string** | (Optional) State or province of the billing address. Recommended format is ISO 3166-2 (ISO 3166-1 alpha-2 country code followed by a 1-3 character subdivision code). | [optional] 
**Country** | **string** | (Required) ISO 3166-1 alpha-2 country code of the billing address. | 
**PostalCode** | **string** | (Optional) Postal/zip code of the billing address. | [optional] 
**CreateTime** | **string** | (Optional) Date and time the address was created. UTC time in Unix epoch format. | [optional] 
**LastUsedTime** | **string** | (Optional) Date and time the address was last used. UTC time in Unix epoch format. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

