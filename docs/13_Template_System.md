# VAS - Template System

Version: 1.0
Status: Draft

---

# Purpose

This document defines the Template System used by VAS.

Templates provide reusable construction logic capable of generating Internal Representation structures.

Templates are not source code generators.

Templates are architecture generators.

Templates construct IR entities through controlled transactions.

---

# Philosophy

A Template is a construction recipe.

A Template describes:

- what should be created
- how entities should be connected
- what rules should be applied
- what contracts should exist

Templates do not describe implementation.

Templates describe architecture and structure.

---

# Core Principles

T1

Templates generate Internal Representation.

---

T2

Templates never generate source code.

---

T3

Templates execute through transactions.

---

T4

Templates must be deterministic.

---

T5

Templates may define parameters.

---

T6

Templates may define validation policies.

---

T7

Templates must support versioning.

---

# Architectural Position

TemplateSet
 ↓
Template
 ↓
Construction Engine
 ↓
Transaction
 ↓
Internal Representation

---

# Responsibilities

Templates are responsible for:

- creating artifacts
- creating symbols
- creating nodes
- creating dependencies
- creating bindings
- registering contracts

Templates are not responsible for:

- source generation
- file creation
- compiler execution

---

# Template Model

Every Template contains:

- Identity
- Metadata
- Parameters
- Validation Rules
- Construction Plan
- Output Definitions

---

# Template Identity

Every Template contains:

TemplateId

Name

Version

Author

Metadata

---

Identity Rules

Identifier must remain immutable.

Version changes are explicit.

Template name may change.

---

# Template Categories

---

## Artifact Template

Creates one or more Artifacts.

Examples:

Page

Form

Dialog

Workflow

Service

Store

---

## Feature Template

Creates a complete feature.

Examples:

CRUD Module

Dashboard

Authentication

Reporting

Notification Center

---

## Architecture Template

Creates architectural structures.

Examples:

Module Structure

Clean Layer

DDD Boundary

API Layer

Event System

---

## Utility Template

Provides supporting structures.

Examples:

DataTable

Search System

Filter System

Pagination

Form Validation

---

# Template Lifecycle

Templates pass through lifecycle states.

---

Draft

Ready

Executing

Validating

Completed

Failed

Deprecated

Archived

---

# Template Parameters

Templates may declare parameters.

Parameters define runtime inputs.

---

Examples

Entity Name

Module Name

Description

Visibility

Route

Target Type

---

# Parameter Types

String

Number

Boolean

Enum

Type Reference

Artifact Reference

Module Reference

Collection

Custom

---

# Parameter Validation

Parameters must be validated before execution.

---

Validation Examples

Required Value

Min Length

Max Length

Regex

Type Compatibility

Custom Rules

---

# Construction Engine

Templates execute through a Construction Engine.

---

Flow

Template
 ↓
Parameters
 ↓
Validation
 ↓
Construction Plan
 ↓
Transaction Creation
 ↓
Execution
 ↓
IR Creation

---

# Construction Plan

The Construction Plan describes intended modifications.

The plan is previewable.

The plan is not execution.

---

Example

Create Artifact:
 CustomerPage

Create Artifact:
 CustomerService

Create Symbol:
 Customer

Create Dependency:
 Page -> Service

Create Route:
 /customers

---

# Preview System

Templates support preview mode.

---

Preview provides:

Artifacts to be created

Dependencies to be created

Symbols to be created

Rules to be attached

Bindings to be registered

---

Preview does not modify the project.

---

# Transaction Generation

Templates create Transactions.

Templates never directly modify IR.

---

Example

Transaction

Create Artifact

Create Type

Create Symbol

Create Dependency

Register Route

---

Transaction execution creates actual project changes.

---

# Artifact Generation

Templates may generate:

Pages

Components

Services

Hooks

Workflows

Stores

Interfaces

Models

Schemas

Custom Artifacts

---

# Symbol Generation

Templates may generate Symbols.

---

Examples

Customer

CustomerService

CreateCustomer

UpdateCustomer

DeleteCustomer

---

# Dependency Generation

Templates may create dependencies.

---

Examples

Page
 ↓
Service

Service
 ↓
Repository

Repository
 ↓
Data Source

---

# Node Generation

Templates generate Node structures.

---

Examples

Form Nodes

Table Nodes

Workflow Nodes

Logic Nodes

Type Nodes

---

# Slot Generation

Templates may define Slots.

---

Examples

Toolbar Slot

Content Slot

Action Slot

Filter Slot

Result Slot

---

Slots become part of generated structures.

---

# Binding Registration

Templates may automatically create Bindings.

---

Examples

Workflow
 ↓
Success Slot

Action Button
 ↓
Submit Workflow

---

# Rule Registration

Templates may register governance rules.

---

Examples

No Circular Dependency

Feature Visibility Rules

Architecture Restrictions

Security Policies

---

# Template Composition

Templates may use other Templates.

---

Examples

Dashboard Template

 ├─ Widget Template
 ├─ Data Source Template
 ├─ Filter Template
 └─ Navigation Template

---

Composition must remain traceable.

---

# Template Inheritance

Templates may extend other Templates.

---

Examples

BaseCrudTemplate

 ↓

CustomerCrudTemplate

---

Inheritance must be explicit.

---

# Template Dependencies

Templates may depend on:

Templates

TemplateSets

Artifacts

Modules

Plugin Features

---

Dependency validation is mandatory.

---

# Template Registry

Projects maintain Template Registries.

---

Responsibilities

Discovery

Lookup

Validation

Execution

Version Resolution

Migration Support

---

# Template Migration

Templates support migration.

---

Examples

CrudTemplate v1
 ↓
CrudTemplate v2

Dashboard v2
 ↓
Dashboard v3

---

Migration must be version-aware.

---

# Governance Integration

Template execution passes through Governance.

---

Flow

Template
 ↓
Validation
 ↓
Rule Evaluation
 ↓
Transaction Approval
 ↓
Execution

---

Invalid templates must not execute.

---

# Versioning Integration

Templates participate in versioning.

---

Tracked Events

Create

Update

Deprecate

Execute

Migrate

Compose

Extend

---

# Plugin Support

Plugins may contribute:

Templates

Validators

Parameters

Builders

Construction Steps

Migration Strategies

---

Plugins must obey Template contracts.

---

# Compiler Relationship

Templates never generate source code.

---

Correct Flow

Template
 ↓
Internal Representation
 ↓
Compiler
 ↓
Source Code

---

Incorrect Flow

Template
 ↓
Source Code

---

This architecture is forbidden.

---

# Design Constraints

Templates must be:

Deterministic

Versionable

Serializable

Composable

Governable

Previewable

Extensible

Reviewable

---

# Long-Term Vision

Templates should evolve into reusable architecture construction units.

Templates must allow software systems to be assembled from architecture patterns rather than source files.

The generated Internal Representation remains the source of truth.

---

# Core Principle

TemplateSets define architecture foundations.

Templates define construction logic.

Artifacts define ownership.

Nodes define implementation.

Dependencies define relationships.

Compilers define translation.

Templates create Internal Representation.

Compilers create Source Code.