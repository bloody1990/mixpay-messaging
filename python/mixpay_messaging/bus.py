"""Azure Service Bus helpers — abstractions in mixpay-messaging repo."""

from __future__ import annotations

import json
import os
import uuid
from dataclasses import dataclass, field
from datetime import datetime, timezone
from typing import Any, Callable, Optional

TOPIC_TRANSFERS = "mixpay.transfers"
TOPIC_CLIENTS = "mixpay.clients"
TOPIC_AUDIT = "mixpay.audit"
TOPIC_CONVERSION = "mixpay.conversion"
QUEUE_EXPORT_JOBS = "mixpay.exports.jobs"
QUEUE_WEBHOOK_DISPATCH = "mixpay.webhooks.dispatch"


@dataclass
class MixPayEvent:
    event_type: str
    client_id: Optional[str]
    payload: dict[str, Any]
    correlation_id: Optional[str] = None
    occurred_at: datetime = field(default_factory=lambda: datetime.now(timezone.utc))

    def envelope(self) -> dict[str, Any]:
        return {
            "eventId": str(uuid.uuid4()),
            "eventType": self.event_type,
            "occurredAt": self.occurred_at.isoformat(),
            "correlationId": self.correlation_id,
            "clientId": self.client_id,
            "payload": self.payload,
        }


class AzureServiceBusPublisher:
    def __init__(self, connection_string: Optional[str] = None):
        self._conn = connection_string or os.getenv("AZURE_SERVICE_BUS_CONNECTION_STRING")

    def publish(self, topic: str, event: MixPayEvent) -> None:
        if not self._conn:
            return
        body = json.dumps(event.envelope())
        # from azure.servicebus import ServiceBusClient, ServiceBusMessage
        # with ServiceBusClient.from_connection_string(self._conn) as client:
        #     sender = client.get_topic_sender(topic_name=topic)
        #     sender.send_messages(ServiceBusMessage(body, subject=event.event_type))
        _ = body

    def send_queue(self, queue: str, event: MixPayEvent) -> None:
        if not self._conn:
            return
        _ = json.dumps(event.envelope())


def start_subscription_worker(
    topic: str,
    subscription: str,
    handler: Callable[[dict[str, Any]], None],
) -> None:
  """Background worker — mixpay-notifications-service, compliance, data-exports."""
  _ = (topic, subscription, handler)
  # ServiceBusClient + ServiceBusReceiver with auto_complete=False
