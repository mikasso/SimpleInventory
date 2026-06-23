# Assumptions and Trade-offs

## 1. Orders snapshot product price on creation

Orders don't have a status, so when a product price changes, all existing orders containing that product have their value recalculated via the `ProductPriceChanged` domain event. 
In a real system, you'd snapshot the price at order time and keep historical pricing.

## 2. No security or authentication

Security and auth were intentionally omitted. This is a showcase/demo project to illustrate CQRS, DDD, and clean architecture patterns.

## 3. Product API is the most comprehensive

Only the product API and its operations were extensively implemented based. The Order API allows only Create and Read operations.

## 4. CQRS uses the same database with separate DbContexts

For true CQRS, the read and write sides would use separate databases with replication between them. Here, the same PostgreSQL database is used by both `InventoryWriteContext` and `InventoryReadContext`, which still follows the CQRS pattern at the application level (separate models, separate contexts, no tracking on reads) without the operational complexity of replication.

## 5. Minimal logging

Logging is limited to Mediator pipeline logging (requests, commands) and ASP.NET Core defaults. There's no structured logging (e.g., Serilog), no log aggregation, and no application-level audit log. Sufficient for local debugging but not production observability.

## 6. No outbox pattern for domain events

Domain events are dispatched after `SaveChangesAsync` commits (see `InventoryWriteContext.SaveChangesAsync`). If an event handler throws (e.g., `RecalculateOrdersWithProduct` fails), the DB write is already committed — no rollback occurs. An outbox pattern would ensure reliable at-least-once delivery and keep the DB write and event publishing consistent.

## 7. Discounts stored as JSON value objects

`Discount` is an abstract polymorphic type (None, Percentage, VolumeBased, Holidays, BlackFriday) stored as a JSON column in the `Orders` table. This simplifies storage — no separate discount tables, joins, or complex mappings — and keeps the discount snapshot always attached to the order. The trade-off is that querying/filtering orders by discount type or properties requires `JSON_VALUE` scans rather than indexed columns, and discount data is duplicated across orders rather than normalized.
