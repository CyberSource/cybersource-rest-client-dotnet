# CyberSource.Model.Iccv1instructionsinstructionIdcredentialsOrderInformationShipTo
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AddressId** | **string** | (Conditional) Reference identifier of the address Conditionality - Required when address is already registered with VACP System. Optional for requests when address fields are provided.  | [optional] 
**District** | **string** | (Optional) Name of the business; Name of the community; c/o Name etc. Notes - Shipping Address - The final recipient&#39;s name will be captured  in deliveryContacts field. Billing Address - The Card Holder or Consumer Name will be recorded as part of Card or Order Information.  | [optional] 
**Address1** | **string** | (Conditional) Address line 1 Conditionality - Required when used with the DPA Registration operation in the Management Service APIs Required when address is used as shipping/delivery Address.  | [optional] 
**Address2** | **string** | (Optional) Address line 2. | [optional] 
**Address3** | **string** | (Optional) Address line 3. | [optional] 
**Locality** | **string** | (Conditional) Address city Conditionality - When used with the DPA Registration operation in the Management  Service APIs at least one of the following is required   - both city and state - zip Required if this is a shipping address in a valid format for the country  | [optional] 
**AdministrativeArea** | **string** | (Conditional) Address state Recommendation to support ISO 3166-2 format i.e. made up of ISO 3166-1 alpha 2 country code,  followed by an alphanumeric string of 3 characters representing the state or sub-division Conditionality -  When used with the DPA Registration operation in the Management Service APIs at least one of the following is required   - both city and state - zip Required if this is a shipping address in a valid format for the country.  | [optional] 
**Country** | **string** | (Required) Address country code ISO 3166-1 alpha-2 country code. | 
**PostalCode** | **string** | (Conditional) Address zip/postal code Conditionality - When used with the DPA Registration operation in th Management Service APIs  at least one of the following is required.   - both city and state   - zip Required if this is a shipping address in a valid format for the country and has a postal code or zip code  | [optional] 
**CreateTime** | **string** | (Optional) Date and time the address was created. UTC time in Unix epoch format. | [optional] 
**LastUsedTime** | **string** | (Optional) Date and time the address was last used. UTC time in Unix epoch format. | [optional] 
**FirstName** | **string** | (Optional) First name of the recipient. | [optional] 
**MiddleName** | **string** | (Optional) Middle name of the recipient. | [optional] 
**LastName** | **string** | (Optional) Last name of the recipient. | [optional] 
**Email** | **string** | (Optional) Consumer-provided email address. | [optional] 
**CountryCallingCode** | **string** | (Required) Phone number country code as defined by the International Telecommunication Union. | 
**PhoneNumber** | **string** | (Required) Phone number without country code. | 
**NumberIsVoiceOnly** | **bool?** | (Optional) Indicates that the phone number provided is not capable of receiving text messages. | [optional] 
**Instructions** | **string** | (Optional) Consumer-provided delivery instructions. | [optional] 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

