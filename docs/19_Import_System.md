# VAS - Import System

Version: 1.0
Status: Draft

---

# Purpose

This document defines the Import System used by VAS.

The Import System reconstructs architecture from external sources and converts it into the VAS Project Format (VPF).

Importing is not reverse compilation.

Importing is architecture reconstruction.

The goal of the Import System is to transform implementation artifacts into architecture artifacts.

---

# Philosophy

Source code contains implementation.

Architecture may be partially hidden.

Importing attempts to reconstruct architecture from implementation.

The Import System must preserve all available information.

Missing architectural information must never be fabricated.

Unknown information must be explicitly marked as unknown.

---

# Core Principles

I1

Import reconstructs architecture.

---

I2

Import never assumes architectural intent.

---

I3

Import preserves source information.

---

I4

Import is traceable through Provenance.

---

I5

Import is governed.

---

I6

Import is reviewable.

---

I7

Import is deterministic.

---

# Architectural Position

External Source

 ↓

Importer

 ↓

Analysis Model

 ↓

Reconstruction Engine

 ↓

Import Model

 ↓

Review

 ↓

VPF

 ↓

Runtime IR

---

# Responsibilities

Import System is responsible for:

- Source Analysis
- Structure Discovery
- Type Discovery
- Symbol Discovery
- Relationship Discovery
- Provenance Creation
- VPF Generation

Import System is not responsible for:

- Source Code Generation
- Architecture Ownership
- Dependency Enforcement

---

# Import Pipeline

Importing occurs in stages.

---

Stage 1

Source Discovery

---

Stage 2

Parsing

---

Stage 3

Analysis

---

Stage 4

Reconstruction

---

Stage 5

Import Model Creation

---

Stage 6

Validation

---

Stage 7

Review

---

Stage 8

VPF Creation

---

Stage 9

Runtime Hydration

---

# Stage 1 - Source Discovery

Purpose:

Identify importable resources.

---

Examples

Files

Directories

Projects

Archives

Repositories

Generated Packages

---

# Stage 2 - Parsing

Purpose:

Understand source structures.

---

Examples

TypeScript AST

TSX AST

Vue SFC Structure

Rust AST

JSON Schema

---

Parsing is language-specific.

Import results are language-independent.

---

# Stage 3 - Analysis

Purpose:

Extract semantic information.

---

Discover

Symbols

Types

Functions

Classes

Interfaces

Components

Imports

Exports

Dependencies

Events

---

Analysis does not create architecture.

---

# Stage 4 - Reconstruction

Purpose:

Create architectural candidates.

---

Examples

React Component

↓

Page Artifact

---

useUsers()

↓

Hook Artifact

---

interface User

↓

Type Artifact

---

Reconstruction produces candidates.

Not final architecture.

---

# Stage 5 - Import Model

Purpose:

Provide reviewable import results.

---

Import Model contains:

Proposed Modules

Proposed Artifacts

Proposed Symbols

Proposed Dependencies

Warnings

Unsupported Elements

---

The Import Model is temporary.

---

# Review Philosophy

Users must understand what will be imported.

Importing is not a blind operation.

---

# Preview System

Import preview displays:

Artifacts

Dependencies

Types

Symbols

Warnings

Conflicts

Provenance information

---

No changes occur during preview.

---

# Review Actions

Accept

Reject

Modify

Merge

Ignore

Map

---

# Levels of Import

VAS supports multiple import levels.

---

## Level 1

Structural Import

---

Discovers:

Files

Exports

Imports

Symbol References

---

Produces:

Basic Artifacts

Symbols

Dependencies

---

## Level 2

Semantic Import

---

Discovers:

Components

Hooks

Services

Models

Types

Workflows

---

Produces:

Architecture Candidates

---

## Level 3

Architecture Reconstruction

---

Attempts to identify:

Domains

Boundaries

Modules

Layers

Responsibilities

---

Architecture reconstruction is advisory.

Not authoritative.

---

# Provenance Integration

Every imported entity receives provenance.

---

Example

Artifact

Origin:
 TypeScript Import

Source:
 src/pages/UserPage.tsx

Importer:
 TSX Importer

---

Provenance is mandatory.

---

# Native Content Support

Some source structures cannot be represented visually.

---

Examples

Advanced Generics

Meta Programming

Complex Functional Pipelines

Custom Framework Logic

---

Unsupported structures become Native Content.

---

Native Content must be preserved.

---

# Native Content Rules

Native Content:

Must remain editable

Must survive saving

Must survive recompilation

Must preserve provenance

---

# Symbol Reconstruction

Imports create Symbols.

---

Example

export interface User

↓

Type Symbol

User

---

export function saveUser

↓

Function Symbol

saveUser

---

# Dependency Reconstruction

Imports reconstruct dependency entities.

---

Example

import { UserService }

↓

Dependency

Page
 ↓
UserService

---

Source text is converted into architecture relationships.

---

# Type Reconstruction

Importers create Type Definitions.

---

Examples

Interface

Type Alias

Enum

Generic

Class Contract

---

Types become VPF entities.

---

# Artifact Reconstruction

Importers create Artifact candidates.

---

Examples

React Component

↓

Component Artifact

---

Context Provider

↓

State Artifact

---

API Client

↓

Integration Artifact

---

# Conflict Detection

Import must detect conflicts.

---

Examples

Duplicate Symbols

Duplicate Types

Module Collisions

Identity Conflicts

Dependency Conflicts

---

# Conflict Resolution

Resolution Strategies

Create New

Merge Existing

Replace Existing

Manual Resolution

---

# Reimport System

Imports support reimporting.

---

Example

VPF Entity

↓

Source Change

↓

Reimport

↓

Synchronization

---

Reimport relies on Provenance.

---

# Partial Import

Projects may import subsets.

---

Examples

Single File

Single Module

Single Folder

Specific Artifact Group

---

# Incremental Import

Future Support

---

Source Change

↓

Affected Entities Only

↓

Incremental Reconstruction

---

Avoid full project import.

---

# Import Diagnostics

Importers generate diagnostics.

---

Categories

Info

Warning

Error

Critical

Unsupported

Ambiguous

---

# Import Registry

Projects maintain importer registrations.

---

Responsibilities

Discovery

Selection

Execution

Validation

Compatibility

---

# Importer Plugins

All importers are plugins.

---

Examples

TypeScript Importer

React Importer

Vue Importer

Rust Importer

C# Importer

---

Core VAS does not contain framework-specific parsers.

---

# Governance Integration

Import results must pass governance validation before becoming VPF entities.

---

Flow

Import Model

↓

Governance

↓

Approval

↓

VPF

---

Invalid structures must not be silently imported.

---

# Runtime IR Integration

Accepted imports update:

VPF

↓

Runtime IR

↓

Indexes

↓

Resolution Services

---

# Storage Integration

Imports create VPF changes.

Imports do not bypass storage systems.

---

Imports must generate:

Transactions

Provenance Records

Version History

---

# Versioning Integration

Every import operation is versioned.

---

Tracked Events

Import

Update

Merge

Replace

Reimport

Conflict Resolution

---

# Design Constraints

Import must be:

Deterministic

Traceable

Governable

Reviewable

Recoverable

Extensible

Plugin Based

Language Independent

---

# Long-Term Vision

The Import System should become a universal architecture reconstruction platform.

Source code becomes an input.

Architecture becomes the result.

VAS understands implementation and reconstructs architecture from it.

---

# Core Principle

Compilers transform architecture into implementation.

Importers reconstruct architecture from implementation.

VPF remains the architectural truth.

Provenance preserves origin.

Governance preserves integrity.

Importing is reconstruction, not reverse generation.