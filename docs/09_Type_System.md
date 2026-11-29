# VAS - Type System

Version: 1.0
Status: Draft

---

# Purpose

This document defines the Type System used by VAS.

The Type System provides the foundation for:

- Data Modeling
- Contracts
- Validation
- Dependency Analysis
- Symbol Definitions
- Node Compatibility
- Compilation
- Reverse Compilation

The Type System is independent from any programming language.

The Type System is a core architecture subsystem.

---

# Philosophy

Types describe meaning.

Not implementation.

The Type System exists to describe information structures and behavioral contracts.

Programming language types are generated projections.

---

# Core Principles

---

## T1

Types are architecture entities.

Not language entities.

---

## T2

Types must exist independently of generated source code.

---

## T3

Every type must be uniquely identifiable.

---

## T4

Type relationships are first-class entities.

---

## T5

Type compatibility must be resolvable without source code.

---

# Type Hierarchy

Project
 ↓
Type Registry
 ↓
Type Definition
 ↓
Type Member

---

# Type Registry

Every Project owns a global Type Registry.

---

Responsibilities

Discovery

Resolution

Validation

Compatibility Analysis

Compilation Support

Import Support

---

# Type Identity

Each Type Definition contains:

- Type Id
- Name
- Category
- Owner Artifact
- Metadata

---

Identity Rules

Type Name may change.

Type Id must remain stable.

References must target Type Id.

Never Type Name.

---

# Type Categories

VAS supports multiple type categories.

---

# Primitive Types

Represent atomic values.

Examples

String

Number

Boolean

Date

Binary

Guid

Unknown

Any

Void

Null

Undefined

---

# Object Types

Represent structured objects.

Examples

User

Address

Invoice

Configuration

---

# Collection Types

Represent collections.

Examples

List<T>

Set<T>

Dictionary<K,V>

Queue<T>

Stack<T>

---

# Enum Types

Represent constrained value sets.

Examples

Status

Role

Priority

Theme

---

# Union Types

Represent alternative values.

Examples

String | Number

Active | Disabled

---

# Generic Types

Represent parameterized definitions.

Examples

Result<T>

Repository<T>

Response<T>

---

# Function Types

Represent executable signatures.

Examples

SaveUser()

CreateReport()

Validate()

---

# Contract Types

Represent architecture contracts.

Examples

Service Contract

Plugin Contract

Compiler Contract

Template Contract

---

# Object Model

Object Types contain Members.

---

Example

User

- Id
- Name
- Email
- Status

---

# Type Member

Every member contains:

- Identity
- Name
- Type Reference
- Metadata

---

# Type Relationships

Types may be connected.

---

Relationship Types

References

Contains

Extends

Implements

Constrains

Specializes

Composes

Aggregates

---

# Type Reference

A Type may reference another Type.

---

Example

User
 ↓
Address

Address becomes a dependency.

---

# Inheritance

VAS supports inheritance.

---

Example

Entity
 ↓
User

---

Rules

Inheritance must be explicit.

Inheritance cycles are forbidden.

---

# Interface Contracts

Types may define contracts.

---

Example

IRepository

requires:

Get()

Save()

Delete()

---

Contracts are architecture-level concepts.

---

# Generic Support

Generics are core features.

---

Examples

Repository<T>

Result<T>

PagedResult<T>

---

Generic Constraints

must be supported.

---

Example

Repository<T extends Entity>

---

# Type Compatibility

Type compatibility is evaluated by the Type System.

Not the compiler.

---

Compatibility Categories

Compatible

Convertible

Incompatible

Unknown

Restricted

---

# Compatibility Rules

Examples

String
 ↓
String

Compatible

---

String
 ↓
Number

Incompatible

---

AdminUser
 ↓
User

Compatible

---

# Type Resolution

All type references must be resolvable.

---

Resolution Process

Reference
 ↓
Registry Lookup
 ↓
Validation
 ↓
Resolved Type

---

# Resolution States

Resolved

Missing

Ambiguous

Invalid

Deprecated

---

# Type Validation

Every type participates in governance.

---

Validation Categories

Naming

Compatibility

Inheritance

Generics

Contracts

Dependencies

Architecture

---

# Type Graph

The Type Graph is derived.

The registry remains the source of truth.

---

Examples

User
 ↓
Address
 ↓
Country

---

The graph exists only as a view.

---

# Node Integration

Nodes may expose type contracts.

---

Examples

Input Node

Output: String

---

Transform Node

Input: User

Output: UserDto

---

Workflow Node

Input: Event

Output: Result

---

# Symbol Integration

Types may expose Symbols.

Symbols may reference Types.

---

Example

UserService
 ↓
User

---

The Symbol System and Type System remain independent but connected.

---

# Dependency Integration

Type references create dependencies.

---

Example

Order
 ↓
Customer

↓

Type Dependency

---

Dependency creation must be automatic.

---

# Compiler Integration

Compilers consume Type Definitions.

Compilers generate language-specific types.

---

Examples

Type Definition
 ↓
TypeScript Interface

Type Definition
 ↓
C# Class

Type Definition
 ↓
Rust Struct

---

# Reverse Compilation

Importers must reconstruct Types.

---

Example

TypeScript Interface
 ↓
Type Definition

---

Rust Struct
 ↓
Type Definition

---

# Governance Integration

Rules may operate on Types.

---

Examples

No Circular Inheritance

No Forbidden References

Naming Standards

Contract Requirements

---

# Versioning Integration

Every Type is versioned.

---

Tracked Events

Create

Rename

Move

Delete

Extend

Specialize

Merge

Split

---

# Plugin Support

Plugins may add:

Custom Type Categories

Custom Validators

Custom Resolvers

Custom Compatibility Rules

Custom Metadata

---

Plugins may not violate core identity rules.

---

# Design Constraints

The Type System must be:

Framework Independent

Language Independent

Serializable

Versionable

Deterministic

Extensible

Auditable

---

# Long-Term Vision

The Type System should become the universal semantic layer of VAS.

All architecture entities ultimately communicate through Types.

Types define understanding.

Symbols define accessibility.

Dependencies define relationships.

Nodes define behavior.

Artifacts define architecture.

---

# Core Principle

A Type describes meaning.

A Symbol describes identity.

A Dependency describes necessity.

A Node describes behavior.

A Compiler describes translation.

The Type System is responsible only for meaning.