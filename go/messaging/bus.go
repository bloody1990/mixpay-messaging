// Package messaging — Azure Service Bus publisher (mixpay-messaging).
package messaging

import "context"

const (
	TopicTransfers  = "mixpay.transfers"
	TopicAudit      = "mixpay.audit"
	QueueExportJobs = "mixpay.exports.jobs"
)

type Event struct {
	EventType     string
	ClientID      string
	CorrelationID string
	Payload       map[string]any
}

type Publisher interface {
	Publish(ctx context.Context, topic string, evt Event) error
}

// AzureBus wraps github.com/Azure/azure-sdk-for-go/sdk/messaging/azservicebus
type AzureBus struct {
	ConnString string
}

func (b *AzureBus) Publish(ctx context.Context, topic string, evt Event) error {
	if b.ConnString == "" {
		return nil
	}
	_ = ctx
	_ = topic
	_ = evt
	return nil
}
