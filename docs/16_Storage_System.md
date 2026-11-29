# VAS - Storage System

Version: 1.0
Status: Draft

---

# Purpose

This document defines the Storage System used by VAS.

The Storage System is responsible for persistence, recovery and portability of all platform data.

Storage must support:

- Internal Representation
- Versioning
- Governance
- Plugins
- Workspaces
- Projects

The Storage System is not the source of truth.

The Internal Representation remains the source of truth.

Storage is a persistence mechanism.

---

# Philosophy

Storage exists to persist architecture.

Storage does not define architecture.

Storage should remain:

- Human Readable
- Portable
- Recoverable
- Deterministic
- Git Friendly

The platform must never depend on proprietary storage formats.

---

# Core Principles

SP1

IR is the source of truth.

---

SP2

Workspace storage and Project storage are separate.

---

SP3

Storage must be human readable.

---

SP4

Storage must be git friendly.

---

SP5

Storage stores entities.

Not graphs.

---

SP6

Graphs are derived structures.

---

SP7

Current state and transaction history coexist.

---

SP8

Storage must be recoverable.

---

SP9

Storage must support migration.

---

SP10

Storage must support future collaboration.

---

# Storage Domains

VAS defines two storage domains.

---

Workspace Storage

User-centric storage.

---

Project Storage

Architecture-centric storage.

---

# Workspace Storage

Purpose:

Persist the user's working environment.

---

Stores

Sessions

Window Layouts

Editor State

Temporary Projects

Bookmarks

Preferences

Caches

Recovery State

---

Workspace Storage never contains architecture ownership.

---

# Project Storage

Purpose:

Persist software architecture.

---

Stores

Projects

Modules

Artifacts

Symbols

Nodes

Dependencies

Types

Rules

Transactions

Snapshots

Plugin Data

---

# Storage Architecture

Runtime Layer

↓

Persistence Layer

↓

Physical Storage

---

# Runtime Layer

Exists in memory only.

Contains:

IR

Indexes

Caches

Computed Graphs

Compiled Views

Search Indexes

---

Runtime data is not persisted directly.

---

# Persistence Layer

Responsible for serialization.

---

Responsibilities

Load

Save

Migrate

Recover

Validate

Backup

---

The Persistence Layer converts runtime entities into persistent structures.

---

# Physical Storage

Stores serialized entities.

---

Requirements

Readable

Portable

Inspectible

Versionable

Recoverable

---

# Serialization Philosophy

Storage serializes entities.

Storage does not serialize views.

---

Serialize

Project

Artifact

Type

Symbol

Node

Dependency

Rule

Transaction

---

Do Not Serialize

Dependency Graph

Type Graph

Workflow Graph

Module Graph

UI Graph

---

Graphs are reconstructed.

---

# Storage Format

Primary storage format:

Structured JSON

---

Reasons

Human Readable

Git Friendly

Cross Platform

Tool Independent

Extensible

Reviewable

---

# Project Structure

ProjectRoot

.vas/

├─ project.json

├─ modules/

├─ artifacts/

├─ types/

├─ symbols/

├─ dependencies/

├─ transactions/

├─ snapshots/

├─ plugins/

├─ templates/

├─ rules/

└─ settings/

---

Project storage is self-contained.

---

# Project File

project.json

Contains:

Project Identity

Metadata

Configuration

Version Information

Project References

---

Project file acts as the root manifest.

---

# Module Storage

Each Module may be stored separately.

---

Benefits

Better Diffing

Parallel Development

Improved Merge Resolution

---

# Artifact Storage

Artifacts are stored independently.

---

Examples

artifacts/

customer-page.json

customer-service.json

customer-workflow.json

---

Artifacts remain first-class storage entities.

---

# Type Storage

Types may be stored independently.

---

Examples

types/

user.type.json

order.type.json

address.type.json

---

# Dependency Storage

Dependencies are stored as entities.

---

Store

Identity

Source

Target

Type

Metadata

---

Dependency graphs are reconstructed at runtime.

---

# Transaction Storage

Transactions are persisted separately.

---

Purpose

History

Audit

Recovery

Undo

Redo

Analysis

---

Examples

transactions/

000001.transaction.json

000002.transaction.json

000003.transaction.json

---

Transactions are append-oriented.

---

# Snapshot Storage

Snapshots represent restore points.

---

snapshots/

snapshot_001.json

snapshot_002.json

---

Snapshots provide fast recovery.

---

Transactions provide detailed history.

---

# Hybrid Versioning Model

VAS uses a hybrid persistence model.

---

Current State

↓

Persistent Storage

---

Transactions

↓

History Storage

---

Snapshots

↓

Recovery Storage

---

The system does not rely solely on Event Sourcing.

The system does not rely solely on Snapshots.

Both coexist.

---

# Recovery System

Storage supports recovery.

---

Recovery Types

Crash Recovery

Snapshot Recovery

Transaction Replay

Workspace Recovery

Corruption Recovery

---

# Autosave

Workspace storage supports autosave.

---

Autosave Scope

Temporary Projects

Open Sessions

Editor State

Workspace Layout

Recovery Data

---

Autosave does not commit Project Transactions.

---

# Backup System

Storage supports backups.

---

Backup Types

Manual

Scheduled

Snapshot Based

Archive Based

---

Backups remain external to Versioning.

---

# Migration System

Storage supports format evolution.

---

Migration Targets

Project Format

Workspace Format

Plugin Data

Template Data

Versioning Data

---

Migration must be deterministic.

---

# Storage Validation

Every persistent object is validated.

---

Validation Categories

Identity

References

Integrity

Version Compatibility

Dependency Integrity

Schema Validity

---

Invalid storage must never load silently.

---

# Lazy Loading

Storage may support partial loading.

---

Examples

Load Project Metadata

Load Specific Module

Load Specific Artifact

Load Dependency Group

---

Large projects should not require full project loading.

---

# Search Indexes

Indexes are runtime artifacts.

Not primary storage.

---

Examples

Type Index

Dependency Index

Symbol Index

Search Index

---

Indexes may be rebuilt.

---

# Plugin Storage

Plugins may own storage.

---

Plugin Storage Rules

Must be isolated

Must be serializable

Must be versioned

Must support migration

---

Plugins may not corrupt Core Storage.

---

# Security

Sensitive workspace information must remain separated from project architecture.

---

Examples

Credentials

Tokens

Access Settings

User Secrets

---

Sensitive data should never become part of portable project storage.

---

# Future Collaboration

Storage must support future collaboration systems.

---

Design Requirements

Deterministic Serialization

Stable Identity

Transaction History

Conflict Detection

Merge Support

Auditability

---

# Design Constraints

Storage must be:

Human Readable

Versionable

Recoverable

Portable

Deterministic

Extensible

Git Friendly

Platform Independent

---

# Core Principle

The Internal Representation remains the source of truth.

Storage persists architecture.

Transactions preserve history.

Snapshots preserve recovery.

Workspaces preserve user context.

Projects preserve software architecture.

Storage exists to protect architecture over time.