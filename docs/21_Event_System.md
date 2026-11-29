# VAS - Event System

Version: 1.0
Status: Draft

---

# Purpose

This document defines the Event System used by VAS.

The Event System is responsible for broadcasting state changes and system notifications across the platform.

Events allow subsystems to react to changes without introducing direct dependencies.

The Event System provides:

- Decoupling
- Notifications
- Synchronization
- Runtime Communication
- Plugin Integration
- UI Refreshing
- Index Updates

Events communicate what happened.

Events never define what should happen.

---

# Philosophy

Commands express intent.

Transactions execute changes.

Events notify observers.

---

Command

↓

Transaction

↓

Event

---

Events are the consequence of successfully applied changes.

Events are not responsible for applying changes.

---

# Core Principles

E1

Events are immutable.

---

E2

Events are notifications.

---

E3

Events never modify architecture directly.

---

E4

Events are runtime constructs.

---

E5

Events are transient.

---

E6

Events must remain traceable.

---

E7

Events must be deterministic.

---

# Architectural Position

User

↓

Command

↓

Governance

↓

Transaction

↓

VPF

↓

Runtime IR

↓

Event Bus

↓

Subscribers

---

# Responsibilities

Event System is responsible for:

- Broadcasting notifications
- Decoupling systems
- Synchronizing subsystems
- Runtime communication
- Plugin notifications

Event System is not responsible for:

- Architecture modification
- Persistence
- Validation
- Governance
- Storage

---

# Event Architecture

Event System

 ├─ Event Bus
 ├─ Event Registry
 ├─ Event Publishers
 ├─ Event Subscribers
 ├─ Event Routing
 └─ Event Filters

---

# Event Lifecycle

Created

Published

Delivered

Consumed

Completed

Expired

---

Events are short-lived.

Events are not permanent entities.

---

# Event Model

Every Event contains:

EventId

EventType

Timestamp

Source

Payload

Metadata

---

# Event Identity

Events possess unique identifiers.

Event identifiers are runtime scoped.

Events are not versioned entities.

---

# Event Categories

---

## Project Events

Examples

ProjectCreated

ProjectLoaded

ProjectSaved

ProjectClosed

---

## Module Events

Examples

ModuleCreated

ModuleRenamed

ModuleDeleted

---

## Artifact Events

Examples

ArtifactCreated

ArtifactUpdated

ArtifactDeleted

ArtifactMoved

---

## Symbol Events

Examples

SymbolCreated

SymbolRenamed

SymbolDeprecated

---

## Dependency Events

Examples

DependencyCreated

DependencyRemoved

DependencyResolved

---

## Type Events

Examples

TypeCreated

TypeModified

TypeMerged

---

## Node Events

Examples

NodeCreated

NodeDeleted

NodeConnected

NodeDisconnected

PropertyChanged

---

## Template Events

Examples

TemplateApplied

TemplateGenerated

TemplateMigrated

---

## Import Events

Examples

ImportStarted

ImportCompleted

ImportFailed

ReimportCompleted

---

## Compiler Events

Examples

CompilationStarted

CompilationCompleted

CompilationFailed

---

## Plugin Events

Examples

PluginLoaded

PluginEnabled

PluginDisabled

PluginRemoved

---

## System Events

Examples

RuntimeLoaded

RuntimeRefreshed

IndexRebuilt

ValidationCompleted

---

# Event Bus

The Event Bus is the central routing mechanism.

---

Responsibilities

Publish

Subscribe

Route

Filter

Dispatch

---

The Event Bus owns event delivery.

---

# Publishing Model

Events are published after successful changes.

---

Valid Flow

Command

↓

Transaction

↓

Event

---

Invalid Flow

Event

↓

Transaction

---

Events never create transactions.

---

# Subscriber Model

Subscribers listen for events.

Subscribers perform reactions.

---

Examples

UI

Compiler Cache

Search Engine

Plugin Runtime

Analytics

Reports

---

# Subscription Types

---

## Direct Subscription

Listen to one specific event.

---

Example

ArtifactCreated

---

## Category Subscription

Listen to event groups.

---

Example

All Artifact Events

---

## Wildcard Subscription

Listen to all events.

Reserved for infrastructure.

---

# Event Routing

Routing determines delivery targets.

---

Publisher

↓

Event Bus

↓

Subscribers

---

Publishers do not know subscribers.

Subscribers do not know publishers.

---

# Event Payload

Payload contains contextual information.

---

Examples

Entity Id

Entity Type

Affected References

Affected Module

Affected Project

Metadata

---

Payload must remain lightweight.

---

# Event Filtering

Subscribers may filter events.

---

Examples

Specific Artifact

Specific Module

Specific Type

Specific Project

---

Filtering occurs before processing.

---

# Event Ordering

Events are delivered in order of publication.

---

Ordering Requirements

Deterministic

Predictable

Consistent

---

# Event Scope

Events may have scopes.

---

Examples

Workspace Scope

Project Scope

Module Scope

Runtime Scope

System Scope

---

Scope limits event visibility.

---

# Runtime Integration

Runtime IR publishes events.

---

Examples

Entity Changes

Resolution Changes

Registry Updates

State Changes

---

Runtime remains event-driven.

---

# UI Integration

The UI reacts to events.

---

Examples

Refresh Tree

Refresh Graph

Update Inspector

Update Explorer

---

UI never polls architecture continuously.

---

# Plugin Integration

Plugins use events extensively.

---

Plugins may:

Publish Events

Subscribe Events

Filter Events

React To Events

---

Plugins may not bypass Event Bus.

---

# Search Integration

Search systems subscribe to events.

---

Examples

Artifact Created

↓

Index Update

---

Type Modified

↓

Search Refresh

---

# Compiler Integration

Compilers may subscribe to events.

---

Example

ArtifactChanged

↓

Invalidate Compiler Cache

---

# Governance Integration

Governance may publish events.

---

Examples

ValidationCompleted

ViolationDetected

RepairApplied

---

Governance does not execute through events.

---

# Command Relationship

Commands create changes.

Events announce changes.

---

Commands are authoritative.

Events are informational.

---

# Transaction Relationship

Transactions create state modifications.

Events advertise transaction results.

---

Transactions remain the source of runtime updates.

---

# Versioning Relationship

Events are not version history.

---

Versioning tracks:

Historical Changes

---

Events track:

Runtime Notifications

---

Versioning persists.

Events do not.

---

# Provenance Relationship

Events contribute runtime context.

Provenance remains historical truth.

---

Event

ArtifactCreated

---

Provenance

Created By Template

---

Different responsibilities.

---

# Reliability Requirements

Event System failures must never:

Corrupt VPF

Corrupt Runtime IR

Corrupt Transactions

Corrupt Version History

---

Event delivery must remain isolated.

---

# Event Diagnostics

The Event System provides diagnostics.

---

Metrics

Published Events

Delivered Events

Dropped Events

Subscriber Failures

Event Latency

---

# Future Expansion

The Event System must support:

Distributed Processing

Collaboration

Cloud Synchronization

Remote Plugins

Multi Workspace Environments

without architectural redesign.

---

# Design Constraints

Events must be:

Immutable

Traceable

Deterministic

Lightweight

Isolated

Extensible

Plugin Friendly

---

# Long-Term Vision

The Event System becomes the communication backbone of VAS.

Subsystems no longer depend directly on each other.

All runtime communication flows through Events.

Architecture remains isolated.

Runtime remains reactive.

The platform remains scalable.

---

# Core Principle

Commands express intent.

Transactions apply change.

Events announce outcomes.

Versioning records history.

Provenance records origin.

Governance enforces correctness.

The Event System communicates architectural change throughout the VAS ecosystem.