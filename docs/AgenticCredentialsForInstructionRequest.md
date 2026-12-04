# CyberSource.Model.AgenticCredentialsForInstructionRequest
## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientCorrelationId** | **string** | (Required) Client Correlation Id used during the tokenization or during FIDO assertion. You may reuse a value, but if you do, use the same value consistently across all associated ICC calls. | 
**PaymentInformation** | [**Iccv1tokensPaymentInformation**](Iccv1tokensPaymentInformation.md) |  | 
**DeviceInformation** | [**Iccv1tokensDeviceInformation**](Iccv1tokensDeviceInformation.md) |  | 
**BillTo** | [**Iccv1credentialsforinstructionBillTo**](Iccv1credentialsforinstructionBillTo.md) |  | 
**BuyerInformation** | [**Iccv1credentialsforinstructionBuyerInformation**](Iccv1credentialsforinstructionBuyerInformation.md) |  | 
**ConsumerIdentities** | [**List&lt;Iccv1tokensConsumerIdentity&gt;**](Iccv1tokensConsumerIdentity.md) | (Required) Consumer identities used to identify the consumer. When the consumer is not yet enrolled, include a USER_NAME identity and at least one EMAIL_ADDRESS or MOBILE_PHONE_NUMBER identity.  | 
**AssuranceData** | [**List&lt;Iccv1credentialsforinstructionAssuranceData&gt;**](Iccv1credentialsforinstructionAssuranceData.md) | (Required) Identity verification details proving the consumer or device has been authenticated before the payment operation. At least one entry must be provided. | 
**ConsentData** | [**List&lt;Iccv1tokensConsentData&gt;**](Iccv1tokensConsentData.md) | (Optional) Consent data. | [optional] 
**Mandates** | [**List&lt;Iccv1credentialsforinstructionMandates&gt;**](Iccv1credentialsforinstructionMandates.md) | (Required) The consumer&#39;s spending authorizations available for this request. Each transactionData entry references exactly one of these by mandateId. | 
**IsRecurring** | **bool?** | (Optional) Indicates whether the transaction is recurring. Default value is false. | [optional] 
**PurchaseType** | **string** | (Optional) The kind of purchase this request represents.   Possible values:   - &#x60;PURCHASE_HITL&#x60; - a human is in the loop and actively approving this purchase.   - &#x60;PURCHASE_AUTONOMOUS&#x60; (Default) - the agent is making this purchase autonomously on the consumer&#39;s behalf.   - &#x60;PURCHASE_RECURRING&#x60; - this purchase is part of a recurring series; use with mandates whose recurringPaymentInformation is set.  | [optional] 
**TransactionData** | [**List&lt;Iccv1credentialsforinstructionTransactionData&gt;**](Iccv1credentialsforinstructionTransactionData.md) | (Required) Transaction data for this request. Exactly one entry is accepted; sending more than one is rejected with HTTP 400. | 
**Agent** | [**Iccv1credentialsforinstructionAgent1**](Iccv1credentialsforinstructionAgent1.md) |  | 

## Extensibility

This model derives from `ExtensibleModel`, so it can round-trip JSON fields that are not (yet) defined as typed properties above:

- `SetExtraField(string jsonName, object value)` &mdash; set a field that is not mapped to a property.
- `GetExtraField<T>(string jsonName)` / `TryGetExtraField<T>(string jsonName, out T value)` &mdash; read an unmapped field.

Unknown fields received in a response are preserved and re-serialized on the next request. Setting the same field both as a typed property and via `SetExtraField` throws at serialization time (serialize-time conflict guard).

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

