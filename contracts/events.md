# MixPay domain events (Azure Service Bus)

Envelope (all topics):

```json
{
  "eventId": "uuid",
  "eventType": "transfer.completed",
  "occurredAt": "2026-05-14T20:00:00Z",
  "correlationId": "request-id or trace",
  "clientId": "merchant uuid",
  "payload": { }
}
```

## transfer events (`mixpay.transfers`)

| eventType | publisher | consumers |
|-----------|-----------|-----------|
| `transfer.queued` | payments-api | audit |
| `transfer.routed` | payments-api | audit, pricing (optional) |
| `transfer.completed` | payments-api, exchange-* | ledger, notifications, compliance, pricing, audit |
| `transfer.failed` | payments-api, exchange-* | notifications, compliance, audit |
| `transfer.retry_requested` | admin-api | payments-api (also HTTP) |

## client events (`mixpay.clients`)

| eventType | publisher | consumers |
|-----------|-----------|-----------|
| `client.suspended` | admin-api | compliance, notifications, audit |
| `client.fee_override_created` | admin-api | audit |

## conversion events (`mixpay.conversion`)

| eventType | publisher | consumers |
|-----------|-----------|-----------|
| `conversion.quote_created` | payments-api | audit, pricing |
| `conversion.quote_accepted` | payments-api | notifications, audit |

## audit events (`mixpay.audit`)

Mirror of HTTP `POST /v1/exports/audit` — dual-write during migration (TDD-040).

_maintained by @platform · do not rename without version bump_
