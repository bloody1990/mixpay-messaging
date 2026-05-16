# mixpay-messaging

**Abstractions** for async domain events. **Implementation:** Azure Service Bus (topics + subscriptions in prod; emulator locally).

## layout

| path | purpose |
|------|---------|
| `contracts/events.md` | canonical event names + payloads |
| `deploy/servicebus-emulator-config.json` | local emulator topology |
| `dotnet/` | `IMixPayEventBus` + `AzureServiceBusEventBus` |
| `python/mixpay_messaging/` | publish/consume helpers |
| `go/messaging/` | thin publisher interface |

## topology (Azure Service Bus)

| topic | publishers | subscribers (subscription) |
|-------|------------|----------------------------|
| `mixpay.transfers` | payments-api, exchange-* | notifications (`webhooks`), compliance (`screening`), ledger (`settlement`), pricing (`ingest`) |
| `mixpay.clients` | admin-api | compliance (`lifecycle`), data-exports (`audit`) |
| `mixpay.audit` | all services | data-exports (`warehouse`) |
| `mixpay.conversion` | payments-api | notifications (`webhooks`), data-exports (`warehouse`) |

Queues (command-style, single consumer):

| queue | producer | consumer |
|-------|----------|----------|
| `mixpay.exports.jobs` | admin-api, compliance | data-exports |
| `mixpay.webhooks.dispatch` | notifications (fan-out retry) | notifications worker |

Sync HTTP is still used for **request/response** paths; events are for fan-out, retries, and decoupling.

## local

`docker compose` includes `servicebus-emulator`. Connection string:

```
Endpoint=sb://servicebus-emulator;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SB_LOCAL_KEY;UseDevelopmentEmulator=true
```

_env: `AZURE_SERVICE_BUS_CONNECTION_STRING`_
