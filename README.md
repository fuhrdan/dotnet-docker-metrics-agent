Why the Agent and API Are Separate Services

This project intentionally separates metrics collection from metrics ingestion into two independent services:

Metrics.Agent – a background service that collects system metrics

Metrics.Api – an ASP.NET Core Web API that receives and exposes metrics

This separation is deliberate and mirrors how monitoring systems are built in production environments.

Metrics.Agent (Collector)

Purpose:
Runs close to the system being monitored and periodically collects metrics such as CPU and memory usage.

Characteristics:

Console application using the .NET Generic Host

Runs as a long-lived background service

Collects OS-level metrics via /proc (Linux/container-native)

Pushes metrics to the API over HTTP

Configured entirely via environment variables

Why it’s separate:

Can be deployed per-host, per-container, or per-node

Can run with minimal privileges and resource usage

Can be restarted or scaled independently of the API

Avoids exposing OS-level access in the API process

Metrics.Api (Ingestion + Query)

Purpose:
Acts as a centralized endpoint for receiving, storing, and serving metrics.

Characteristics:

ASP.NET Core Web API

Stateless HTTP endpoints

No background workers or OS-level metric access

Responsible only for validation, storage, and retrieval

Exposes health checks and query endpoints

Why it’s separate:

Can be scaled horizontally behind a load balancer

Keeps attack surface small (no system access)

Supports multiple agents sending metrics concurrently

Cleanly supports future storage backends (Redis, SQL, Prometheus, etc.)

Why Not Combine Them?

Combining metric collection and ingestion into a single service creates several problems:

Tight coupling between OS access and HTTP serving

Harder horizontal scaling

Increased security risk

Difficult containerization

Reduced fault isolation

By separating concerns:

A failing agent does not affect the API

The API can be upgraded or scaled independently

Agents can run in different environments (VMs, containers, edge nodes)

Real-World Parallels

This architecture mirrors common production systems:

Prometheus Node Exporter → Prometheus Server

Telegraf → InfluxDB

CloudWatch Agent → CloudWatch API

Datadog Agent → Datadog Ingest