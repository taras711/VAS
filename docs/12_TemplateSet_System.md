# VAS - TemplateSet System

Version: 1.0
Status: Draft

---

# Purpose

This document defines the TemplateSet System used by VAS.

TemplateSets provide the architectural foundation for Projects.

A TemplateSet defines:

- Architecture Standards
- Default Modules
- Governance Policies
- Available Templates
- Build Targets
- Development Paradigms

TemplateSets describe how a project should be structured.

TemplateSets do not generate source code.

TemplateSets generate Internal Representation structures.

---

# Philosophy

A TemplateSet represents an architectural blueprint.

It defines:

how a project is organized

not

how source code is written.

TemplateSets are architecture-first concepts.

---

# Core Principles

TS1

TemplateSets create architecture.

---

TS2

TemplateSets generate Internal Representation.

---

TS3

TemplateSets never generate source code.

---

TS4

TemplateSets may define governance defaults.

---

TS5

TemplateSets remain framework independent whenever possible.

---

TS6

TemplateSets are reusable.

---

# Architectural Position

Project Creation

 ↓

TemplateSet

 ↓

Project Structure

 ↓

Templates

 ↓

Artifacts

 ↓

Nodes

---

# Responsibilities

TemplateSets define:

- Project Structure
- Module Structure
- Rule Configuration
- Default Contracts
- Template Registry
- Initial Artifacts
- Target Profiles

TemplateSets do not define implementation.

---

# TemplateSet Model

Every TemplateSet contains:

- Identity
- Metadata
- Configuration
- Templates
- Rules
- Defaults

---

# TemplateSet Identity

Each TemplateSet has:

- TemplateSetId
- Name
- Version
- Author
- Metadata

Identifiers must remain stable.

Names may change.

---

# TemplateSet Categories

---

## Framework TemplateSet

Provides framework-specific architecture.

Examples:

React + Vite

React + Tauri

Vue + Vite

Svelte

Angular

---

## Architecture TemplateSet

Provides architecture-focused foundations.

Examples:

Clean Architecture

DDD

 MVVM

 Layered Architecture

 Modular Monolith

---

## Enterprise TemplateSet

Provides governance-focused foundations.

Examples:

Enterprise Standard

 Banking Standard

 Security Enhanced

 Government Compliance

---

## Product TemplateSet

Provides domain-specific foundations.

Examples:

Dashboard Application

 CRM

 ERP

 E-Commerce

 Internal Tool

---

# TemplateSet Lifecycle

States:

Draft

Active

Deprecated

Archived

Removed

---

# Project Creation Flow

TemplateSet

 ↓

Project Initialization

 ↓

Module Creation

 ↓

Rule Registration

 ↓

Template Registration

 ↓

Project Ready

---

# Default Modules

TemplateSets may provide predefined Modules.

---

Example

React + Tauri

Modules:

UI

Application

Domain

Infrastructure

Shared

---

Example

Simple SPA

Modules:

UI

Shared

---

# Governance Definitions

TemplateSets may provide default governance.

---

Examples

Allowed Dependencies

Visibility Rules

Naming Standards

Architecture Restrictions

Security Policies

---

# Default Rule Packs

TemplateSets may automatically install Rule Packs.

---

Examples

Clean Architecture Rules

 React Rules

 Type Rules

 Security Rules

 Performance Rules

---

# Artifact Presets

TemplateSets may provide predefined Artifacts.

---

Examples

App Shell

Root Layout

Router

Theme Provider

Application Bootstrap

---

Artifact creation remains customizable.

---

# Compiler Profiles

TemplateSets may define preferred compiler configurations.

---

Examples

React Compiler

Vue Compiler

Tauri Compiler

Multi Target Compiler

---

TemplateSets do not own Compilers.

TemplateSets reference Compiler Profiles.

---

# Import Profiles

TemplateSets may define import behavior.

---

Examples

React Import Profile

Vue Import Profile

Legacy Migration Profile

---

# Template Registry

TemplateSets contain Template Registries.

---

Example

React TemplateSet

Templates

- Page
- Layout
- Form
- Data Table
- Dialog
- Wizard

---

# Configuration Profiles

TemplateSets may include configuration collections.

---

Examples

Development Profile

Production Profile

Enterprise Profile

Testing Profile

---

# Dependency Policies

TemplateSets define allowed architecture relationships.

---

Example

UI
 ↓
Application

Application
 ↓
Domain

Domain
 ↓
Infrastructure

Allowed

---

Infrastructure
 ↓
UI

Forbidden

---

# Extension Support

TemplateSets support extension mechanisms.

---

Examples

Plugin Templates

Template Packs

Enterprise Packs

AI Packs

---

Extensions may contribute:

Templates

Rules

Modules

Metadata

Profiles

---

# Versioning Integration

TemplateSets are versioned.

---

Tracked Changes

Create

Update

Deprecate

Merge

Split

Extend

---

# Governance Integration

TemplateSets automatically register governance defaults.

---

Example

Selected TemplateSet

↓

Rule Registration

↓

Validation Profiles

↓

Project Governance Ready

---

# Project Independence

After project creation:

Project owns its architecture.

TemplateSet becomes a reference.

Projects are not permanently coupled to TemplateSets.

---

# TemplateSet Migration

Projects may migrate between TemplateSets.

---

Examples

Simple SPA

↓

Enterprise SPA

---

React Vite

↓

React Tauri

---

Migration must be governed.

Migration must be versioned.

---

# Plugin Support

Plugins may contribute:

TemplateSets

Profiles

Rule Packs

Module Presets

Artifact Presets

---

Plugins must comply with TemplateSet contracts.

---

# Design Constraints

TemplateSets must be:

Reusable

Deterministic

Serializable

Versionable

Extensible

Governable

---

# Core Principle

A TemplateSet defines architecture.

A Template defines construction.

An Artifact defines ownership.

A Node defines implementation.

A Compiler defines translation.

TemplateSets are architectural blueprints for project creation.