# VAS - Internal Representation

Version: 1.0
Status: Draft

---

# Purpose

This document defines the Internal Representation (IR) used by the Visual Architecture Studio.

The Internal Representation is the primary source of truth within the platform.

All platform subsystems operate directly against the IR.

Examples:

- Workspace
- Compilers
- Importers
- Validators
- Governance
- Plugins

must interact with the IR rather than source files.

---

# Core Philosophy

The Internal Representation is not a source code model.

The Internal Representation is an architecture model.

Source code is a projection of the IR.

Visual editors are projections of the IR.

Dependency graphs are projections of the IR.

The IR itself remains independent from all representations.

---

# Architectural Model

The Internal Representation is divided into two primary layers.

1. Structural Layer
2. Content Layer

---

# Structural Layer

Purpose:

Describe software architecture.

Structural entities represent project organization and relationships.

Examples:

- Project
- Module
- Artifact
- Symbol
- Reference

The Structural Layer is framework independent.

---

# Content Layer

Purpose:

Describe implementation content.

Content entities represent the actual content inside artifacts.

Examples:

- UI Nodes
- Logic Nodes
- Type Nodes
- Workflow Nodes

The Content Layer is extensible.

---

# Internal Representation Overview

Project
 ├─ Modules
 ├─ Artifacts
 ├─ Symbols
 ├─ Connections
 ├─ Rules
 └─ Metadata

Artifacts
 ├─ Nodes
 ├─ Symbols
 ├─ References
 └─ Metadata

Nodes
 ├─ Properties
 ├─ Inputs
 ├─ Outputs
 └─ Metadata

---

# Identity System

Every entity within the Internal Representation must have a stable identity.

Names are not identifiers.

Paths are not identifiers.

References are not identifiers.

Every entity receives a globally unique identifier.

---

## Entity Identity Rules

Identifiers:

- must be immutable
- must remain stable across refactoring
- must survive import/export cycles
- must survive file moves
- must survive renames

---

## Example

Invalid:

UserService

Valid:

artifact_9d20f174

The visible name may change.

The identity must never change.

---

# Structural Layer

---

# Project

Purpose:

Root container of the entire system.

A Project contains all information necessary to describe a software system.

---

## Responsibilities

- own modules
- own artifacts
- own project settings
- own template configuration
- own governance configuration

---

## Relationship Rules

Project
 → Modules

Project
 → Artifacts

Project
 → Rules

---

# Module

Purpose:

Represent logical architecture boundaries.

Modules are architectural concepts.

Modules are not folders.

---

## Examples

Authentication

Users

Billing

Reporting

Infrastructure

---

## Benefits

Modules allow:

- dependency restrictions
- ownership boundaries
- architecture analysis
- governance rules

---

# Artifact

Purpose:

Primary architecture element.

Artifacts represent meaningful software entities.

Artifacts are first-class objects inside VAS.

---

## Examples

Page

Component

Service

Store

Hook

API Client

Interface

Type

Enum

Workflow

Domain Model

---

## Artifact Responsibilities

Artifacts own:

- Nodes
- Internal Symbols
- References
- Metadata

Artifacts do not own files.

---

# Symbol

Purpose:

Represent addressable entities.

A Symbol is something that can be referenced.

---

## Examples

User

UserService

saveUser

USER_ROLE

CustomerRepository

---

## Symbol Characteristics

Symbols are:

- globally identifiable
- referenceable
- importable
- exportable

---

# Reference

Purpose:

Create symbolic relationships.

Reference does not imply ownership.

Reference does not imply implementation.

Reference only expresses dependency.

---

# Connection

Purpose:

Represent relationships between entities.

Connections exist independently from source code.

---

## Connection Types

IMPORTS

EXPORTS

USES

OWNS

CALLS

IMPLEMENTS

EXTENDS

BINDS

CONTAINS

DEPENDS_ON

---

# Connection Rules

Connections are directional.

Connections must be validated.

Connections must remain traceable.

---

# Content Layer

Purpose:

Represent implementation content.

All implementation constructs are represented as Nodes.

---

# Node

Node is the fundamental content unit.

Nodes are framework-independent whenever possible.

Nodes describe behavior and structure.

---

## Node Characteristics

Every Node contains:

- Identity
- Type
- Metadata
- Properties
- Connection Points

---

## Node Categories

UI Nodes

Logic Nodes

Type Nodes

Workflow Nodes

System Nodes

---

# UI Nodes

Represent visual elements.

Examples:

Button

Input

Grid

Container

Table

Text

Icon

Modal

---

# Logic Nodes

Represent executable operations.

Examples:

Condition

Loop

Assignment

Transform

Validation

API Request

Navigation

---

# Type Nodes

Represent type definitions.

Examples:

Interface

Property

Type

Enum

Generic

Constraint

---

# Workflow Nodes

Represent execution flow.

Examples:

Click Event

Load Event

Submit Event

Branch

Sequence

Parallel Execution

---

# System Nodes

Represent internal platform functionality.

Examples:

Import Node

Export Node

Template Node

Compiler Node

Plugin Node

---

# Node Ports

Nodes communicate through Ports.

---

## Input Port

Accepts information.

---

## Output Port

Produces information.

---

## Type Port

Defines type constraints.

---

## Control Port

Defines execution flow.

---

# Metadata System

Every IR entity supports metadata.

Metadata contains:

- descriptions
- tags
- annotations
- source mappings
- plugin data

The core must never depend on plugin metadata.

---

# Source Mapping System

Purpose:

Maintain synchronization between source code and IR.

---

## Requirements

Every imported entity may contain:

- source file
- source location
- source range

Source mappings are optional.

Identity mappings are mandatory.

---

# Native Content Support

The IR must support content that cannot be fully transformed into visual form.

Such content is stored as Native Content.

---

## Native Content Rules

Native Content:

- must remain editable
- must remain linked
- must survive regeneration
- must survive export

under all circumstances

---

# Derived Graphs

Graphs are not stored as primary structures.

Graphs are generated views.

---

## Examples

Dependency Graph

Type Graph

Workflow Graph

Module Graph

Artifact Graph

UI Graph

---

# Validation Requirements

Every IR entity must support validation.

Validation state is attached directly to entities.

---

## Validation Levels

Info

Warning

Error

Critical

---

# Core Design Constraints

The Internal Representation must:

- be framework independent
- be language independent
- be extensible
- be deterministic
- be serializable
- be versionable
- support plugins
- support governance
- support bidirectional transformations

---

# IR Principle

Everything is an Entity.

Every Entity has:

- Identity
- Type
- Metadata

Relationships are Connections.

Behavior is represented by Nodes.

Architecture is represented by Artifacts.

Projects are represented by Structural Layers.

Implementations are represented by Content Layers.

The Internal Representation is the only source of truth.