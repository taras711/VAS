# VAS - Context System

Version: 1.0
Status: Draft

---

# Purpose

This document defines the Context System used by VAS.

The Context System provides the primary user interaction model of the platform.

Users do not work directly with:

- Files
- Folders
- Registries
- Internal Runtime Structures

Users work within Contexts.

Contexts represent coherent areas of responsibility, intent, or focus.

---

# Philosophy

Traditional tools organize work around files.

VAS organizes work around Contexts.

A Context represents a problem space.

Not a storage location.

Not a project entity.

Not a runtime object.

Contexts are user-centric projections of architecture.

---

# Core Principles

CTX1

Contexts are experience constructs.

---

CTX2

Contexts do not own architecture.

---

CTX3

Contexts aggregate architecture.

---

CTX4

Contexts are dynamic.

---

CTX5

Contexts may span projects.

---

CTX6

Contexts are query driven.

---

CTX7

Contexts are first-class workspace entities.

---

# Architectural Position

Workspace

 ↓

Context

 ↓

Perspective

 ↓

View

 ↓

Toolset

---

# Context Definition

A Context is a logical working space composed from multiple architecture entities.

Contexts may contain:

Modules

Artifacts

Types

Dependencies

Rules

Workflows

History

Provenance

Metrics

---

Contexts own references.

Not entities.

---

# Context Model

Context

 ├─ Identity
 ├─ Definition
 ├─ Scope
 ├─ Filters
 ├─ Views
 ├─ Toolsets
 └─ Metadata

---

# Context Identity

Every Context contains:

ContextId

Name

Description

Category

Owner

Metadata

---

# Context Categories

---

## Domain Context

Represents a business domain.

Examples

Customer Management

Billing

Orders

Inventory

Identity

---

## Feature Context

Represents a feature area.

Examples

User Registration

Checkout

Authentication

Notifications

---

## Workflow Context

Represents process flows.

Examples

User Onboarding

Order Processing

Invoice Approval

Import Flow

---

## Analysis Context

Represents diagnostic focus.

Examples

Performance

Security

Dependency Analysis

Technical Debt

---

## Governance Context

Represents policy scope.

Examples

Architecture Rules

Security Policies

Validation Results

Compliance

---

## Operations Context

Represents operational areas.

Examples

Build System

Plugins

Targets

Deployments

---

# Context Definition Model

Contexts are defined through criteria.

---

Examples

Include:

Module = Customer

ArtifactType = Page

DependencyDepth = 2

---

Result

Customer Context

---

# Dynamic Contexts

Contexts may be generated dynamically.

---

Example

Show everything related to:

Customer Registration

---

Result

Module

Artifacts

Types

Dependencies

Rules

History

---

No predefined structure required.

---

# Saved Contexts

Contexts may be persisted.

---

Examples

Customer Domain

Architecture Review

Security Review

Dependency Analysis

---

Saved Contexts belong to Workspace.

Not Project Architecture.

---

# Context Sources

Contexts may originate from:

Manual Selection

Saved Query

Plugin

Template

AI Suggestion

Governance Analysis

Search Result

---

# Context Query Engine

VAS provides Context Queries.

---

Examples

All Artifacts using:

UserService

---

All Types affecting:

Customer Module

---

All Dependencies touching:

Security Layer

---

# Context Composition

Contexts may contain other Contexts.

---

Example

Customer Domain

 ├─ Registration Context
 ├─ Profile Context
 └─ Reporting Context

---

Composition remains logical.

Not ownership.

---

# Context Scope

Contexts can operate at:

Project Scope

Module Scope

Feature Scope

Domain Scope

Workspace Scope

Cross Project Scope

---

# Context Lifecycle

Created

Active

Pinned

Shared

Archived

Removed

---

# Context Navigation

Navigation begins with Context.

Not with Artifacts.

---

Example

Open:

Customer Context

---

Then choose:

Architecture View

Workflow View

Source View

Analysis View

---

# Context Persistence

Contexts may be:

Temporary

Personal

Shared

Generated

---

Persistence belongs to Workspace.

Not VPF.

---

# Context Intelligence

Contexts should evolve intelligently.

---

Examples

Recent Activity

Frequently Used Artifacts

Related Dependencies

Relevant Rules

Suggested Views

---

# Context Inspector

Every Context exposes:

Overview

Contents

Dependencies

Rules

Metrics

History

Provenance

---

# AI Integration

AI may create Contexts.

---

Examples

Find everything involved in:

Customer Registration

---

Create:

Security Audit Context

---

Create:

Refactoring Context

---

# Plugin Integration

Plugins may contribute:

Context Generators

Context Queries

Context Views

Context Diagnostics

---

# Design Constraints

Contexts must be:

Dynamic

Composable

Traceable

Persistable

Discoverable

Workspace Driven

---

# Long-Term Vision

Contexts become the primary unit of work in VAS.

Users stop navigating architecture manually.

Users enter problem spaces.

Architecture becomes contextual.

Work becomes intent driven.

---

# Core Principle

Architecture stores entities.

Contexts assemble meaning.

Users work within Contexts.

Contexts are the primary user-facing abstraction of VAS.