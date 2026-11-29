# VAS - Command System

Version: 1.0
Status: Draft

---

# Purpose

This document defines the Command System used by VAS.

The Command System is responsible for all modifications performed within the platform.

No subsystem is allowed to modify architecture directly.

All changes must be executed through Commands.

The Command System provides:

- Consistency
- Traceability
- Validation
- Transaction Creation
- History Integration
- Undo Support
- Redo Support

---

# Philosophy

Commands express intent.

Commands do not perform persistence.

Commands do not perform storage.

Commands do not own architecture.

Commands describe what should happen.

Transactions describe what actually happened.

---

# Core Principles

CS1

Every modification starts as a Command.

---

CS2

Commands are immutable.

---

CS3

Commands describe intent.

---

CS4

Commands do not directly modify VPF.

---

CS5

Commands produce Transactions.

---

CS6

Commands are governable.

---

CS7

Commands are versionable.

---

# Architectural Position

User Action

 ↓

Command

 ↓

Validation

 ↓

Governance

 ↓

Transaction

 ↓

VPF

 ↓

Runtime IR

 ↓

Events

---

# Responsibilities

Command System is responsible for:

- Intent Representation
- Validation Entry
- Transaction Creation
- History Integration
- Undo Integration
- Redo Integration
- Audit Support

Command System is not responsible for:

- Storage
- Compilation
- Rendering
- Import Parsing

---

# Philosophy of Intent

Commands represent desired actions.

Examples:

Create Artifact

Delete Artifact

Rename Symbol

Create Dependency

Apply Template

Import File

Move Node

Attach Slot

---

Commands describe intention.

Transactions describe execution.

---

# Command Lifecycle

Created

Validated

Pending

Approved

Executed

Rejected

Failed

Archived

---

# Command Model

Every Command contains:

CommandId

CommandType

IssuedBy

Timestamp

Parameters

Metadata

---

# Command Identity

Every Command must have:

Unique Identifier

Immutable Payload

Immutable Creation Data

---

Commands are never modified after creation.

---

# Command Categories

---

## Project Commands

Examples

Create Project

Open Project

Close Project

Rename Project

---

## Module Commands

Examples

Create Module

Delete Module

Move Module

Rename Module

---

## Artifact Commands

Examples

Create Artifact

Delete Artifact

Move Artifact

Replace Artifact

---

## Symbol Commands

Examples

Create Symbol

Rename Symbol

Deprecate Symbol

Replace Symbol

---

## Dependency Commands

Examples

Add Dependency

Remove Dependency

Redirect Dependency

---

## Type Commands

Examples

Create Type

Modify Type

Merge Types

---

## Node Commands

Examples

Create Node

Delete Node

Connect Node

Disconnect Node

Update Property

---

## Template Commands

Examples

Apply Template

Upgrade Template

Generate Structure

---

## Import Commands

Examples

Start Import

Apply Import

Reimport

Merge Import

---

## Plugin Commands

Examples

Install Plugin

Enable Plugin

Upgrade Plugin

---

# Command Validation

Every Command is validated before execution.

---

Validation Categories

Syntax

Parameters

Permissions

References

State

Governance

---

Invalid commands must never execute.

---

# Governance Integration

Commands pass through Governance.

---

Command

 ↓

Rule Evaluation

 ↓

Approval

 ↓

Execution

---

Governance may:

Approve

Reject

Modify

Escalate

---

# Command Execution

Commands are executed by Command Handlers.

---

Command

 ↓

Handler

 ↓

Transaction

---

Handlers do not update storage directly.

Handlers produce Transactions.

---

# Command Handler

Responsibilities

Validate Context

Resolve References

Create Transaction

Emit Result

---

# Transaction Creation

Commands generate Transactions.

---

Example

Rename Artifact

↓

Transaction

Update Artifact

Update References

Update Dependencies

Create Audit Record

---

One command may create multiple changes.

---

# Command Result

Every execution produces a result.

---

Result Types

Success

Partial Success

Warning

Failure

Cancelled

Blocked

---

# Batch Commands

Commands may be grouped.

---

Examples

Apply Template

Import Project

Refactor Module

---

Batch commands execute atomically.

---

Either:

All succeed

or

None succeed

---

# Composite Commands

Commands may contain other commands.

---

Example

Create CRUD Feature

 ├─ Create Module
 ├─ Create Page
 ├─ Create Service
 ├─ Create Type
 └─ Register Dependencies

---

Composite Commands remain traceable.

---

# Undo System

Undo operates on Commands.

---

Command

 ↓

Transaction

 ↓

Reverse Transaction

---

Commands remain immutable.

Undo creates new actions.

---

# Redo System

Redo re-executes compatible Commands.

---

Redo must remain deterministic.

---

# Audit Integration

Every Command creates Audit Records.

---

Audit Information

Who

When

Why

Parameters

Result

Associated Transaction

---

# Provenance Integration

Commands contribute provenance information.

---

Examples

User Created Artifact

Template Created Artifact

Importer Created Artifact

Plugin Modified Type

---

Provenance stores Command Origin.

---

# Versioning Integration

Commands become part of project history.

---

Project History contains:

Commands

Transactions

Snapshots

Provenance

---

# Runtime IR Integration

Commands never modify Runtime IR directly.

---

Flow

Command

 ↓

Transaction

 ↓

VPF

 ↓

Runtime Synchronization

 ↓

IR Update

---

# Event Integration

Successful Commands emit Events.

---

Examples

ArtifactCreated

ArtifactDeleted

DependencyAdded

NodeConnected

ImportCompleted

CompilationStarted

---

Events are side effects.

Commands remain primary.

---

# Permission System

Commands may require permissions.

---

Examples

Modify Project

Delete Artifact

Install Plugin

Execute Import

Perform Migration

---

Permission checks occur before execution.

---

# Plugin Integration

Plugins may register:

Commands

Handlers

Validators

Policies

Execution Strategies

---

Plugins may not bypass Command execution.

---

# Recovery

Commands support recovery.

---

Failed execution:

Must not corrupt VPF

Must not corrupt Runtime IR

Must not create partial Transactions

---

# Design Constraints

Commands must be:

Immutable

Auditable

Versionable

Deterministic

Traceable

Governable

Composable

Recoverable

---

# Long-Term Vision

The Command System becomes the universal modification mechanism of VAS.

Every architecture change is expressed through commands.

Every command is validated.

Every change is traceable.

Architecture evolves through controlled intent.

---


---

# Vztah k Command Core Layer (CCL)

Command Core Layer (`28_Command_Core_Layer.md`) je textová/konzolová vrstva, která umožňuje uživateli zadávat architekturální záměry ve formě strukturovaných textových příkazů (např. `DO rename artifact UserService TO CustomerService`).

**Rozdíl mezi CCL příkazem a Commandem:**

| Pojem | Definice | Příklad |
|-------|----------|---------|
| **CCL command** | Uživatelský textový vstup zadávaný přes CCL konzoli | `DO rename artifact UserService TO CustomerService` |
| **Command** | Interní neměnitelný objekt v Command Systemu reprezentující záměr modifikace | Command objekt s `CommandId`, `CommandType`, `Parameters`, `Timestamp` |

CCL command je **vstupní forma**, kterou uživatel zadává. Command je **interní reprezentace** tohoto záměru, kterou Command System zpracovává, validuje přes Governance a přeměňuje na Transaction.

CCL commandy nejsou uloženy přímo do IR — jsou nejprve přeloženy na Command objekty, které pak procházejí celým tokem modifikace popsaným v tomto dokumentu.
# Core Principle

Users do not modify architecture.

Plugins do not modify architecture.

Templates do not modify architecture.

Importers do not modify architecture.

All modifications begin as Commands.

Commands create Transactions.

Transactions update VPF.

VPF synchronizes Runtime IR.

The Command System is the controlled entry point for all architectural change.