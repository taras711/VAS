# VAS - Toolset System

Version: 1.0
Status: Draft

---

# Purpose

This document defines the Toolset System used by VAS.

The Toolset System provides capabilities available to the user within a specific context.

Toolsets determine what actions may be performed.

Toolsets do not own architecture.

Toolsets expose capabilities that ultimately execute through the Command System.

---

# Philosophy

Views answer:

"How do I see architecture?"

Toolsets answer:

"What can I do with architecture?"

Toolsets do not contain business logic.

Toolsets expose capabilities.

Commands perform modifications.

---

# Core Principles

TS1

Toolsets expose capabilities.

---

TS2

Toolsets do not bypass Commands.

---

TS3

Toolsets are context aware.

---

TS4

Toolsets are dynamically resolved.

---

TS5

Toolsets are permission aware.

---

TS6

Toolsets are extensible.

---

TS7

Toolsets do not own architecture.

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

 ↓

Commands

 ↓

Transactions

---

# Toolset Definition

A Toolset represents a collection of actions available in a given situation.

Toolsets are not static UI structures.

Toolsets are capability projections.

---

# Toolset Resolution

Toolsets are derived from:

Context

+

Perspective

+

View

+

Selection

+

Permissions

+

Plugin Contributions

↓

Available Capabilities

---

# Example

Context:
 Customer Domain

Perspective:
 Architecture

Selection:
 Customer Module

---

Available Toolset

Create Artifact

Create Dependency

Analyze Module

Validate Rules

Generate Diagram

View Provenance

---

Different selection may produce different Toolsets.

---

# Toolset Model

Every Toolset contains:

ToolsetId

Name

Description

Capabilities

Conditions

Metadata

---

# Toolset Categories

---

## Architecture Toolset

Provides architecture-focused capabilities.

---

Examples

Create Module

Create Artifact

Create Dependency

Refactor Architecture

Analyze Boundaries

Generate Structure

---

## Development Toolset

Provides implementation-focused capabilities.

---

Examples

Create Workflow

Create Node

Connect Nodes

Generate Types

Modify Properties

Preview Source

---

## Analysis Toolset

Provides investigation capabilities.

---

Examples

Impact Analysis

Dependency Analysis

Health Analysis

Complexity Analysis

Usage Analysis

---

## Governance Toolset

Provides validation capabilities.

---

Examples

Run Validation

Inspect Violations

Apply Repairs

Audit Changes

Review Rules

---

## History Toolset

Provides historical capabilities.

---

Examples

View Timeline

Compare Versions

Browse Transactions

View Provenance

Restore Snapshot

---

## Import Toolset

Provides import capabilities.

---

Examples

Import Project

Import Module

Reimport Source

Review Import

Resolve Conflicts

---

## Compilation Toolset

Provides compilation capabilities.

---

Examples

Compile Project

Compile Module

Generate Documentation

View Diagnostics

Manage Targets

---

## Plugin Toolset

Provides extensibility capabilities.

---

Examples

Install Plugin

Enable Plugin

Upgrade Plugin

Configure Plugin

View Dependencies

---

# Capability Model

Capabilities are atomic actions exposed by the platform.

---

Examples

Create

Delete

Move

Rename

Connect

Disconnect

Import

Compile

Validate

Inspect

Analyze

Generate

Export

---

Capabilities are implementation independent.

---

# Capability Definition

Every Capability contains:

CapabilityId

Name

Description

Category

Required Permissions

Associated Commands

Metadata

---

# Capability Types

---

## Command Capability

Executes Commands.

---

Example

Rename Artifact

↓

RenameArtifactCommand

---

## View Capability

Changes representation.

---

Example

Switch To Graph View

---

## Navigation Capability

Changes focus.

---

Example

Open Related Artifact

---

## Analysis Capability

Executes read-only analysis.

---

Example

Find Dependency Cycles

---

## Generation Capability

Creates architecture or outputs.

---

Example

Apply Template

Compile Project

---

# Tool Context

Capabilities may only appear when relevant.

---

Example

Selected Dependency

↓

Show

Remove Dependency

Trace Dependency

Analyze Impact

---

Do Not Show

Create Workflow

Add UI Node

---

Capabilities are contextual.

---

# Dynamic Toolsets

Toolsets are generated at runtime.

---

Toolset

=

Resolved Capability Set

---

Toolsets are not hardcoded.

---

# Toolset Visibility

Capabilities may be:

Visible

Hidden

Disabled

Restricted

---

Visibility depends on:

Permissions

Selection

Rules

Project State

Context

---

# Command Integration

All modifying capabilities ultimately execute Commands.

---

Valid Flow

Capability

↓

Command

↓

Transaction

↓

VPF

↓

Runtime IR

---

Toolsets never modify architecture directly.

---

# Perspective Integration

Perspectives influence available Toolsets.

---

Example

Perspective

Architecture

↓

Architecture Toolset

---

Perspective

Governance

↓

Validation Toolset

---

Perspective

Development

↓

Node Toolset

---

# Context Integration

Contexts influence available Toolsets.

---

Context

Security Review

↓

Security Analysis

Governance

Audit

---

Context

Workflow Design

↓

Workflow Tools

Execution Tools

Validation Tools

---

# View Integration

Views may require View-specific capabilities.

---

Graph View

↓

Layout Graph

Focus Node

Auto Arrange

---

Table View

↓

Sort

Group

Filter

---

These remain presentation capabilities.

---

# Inspector Integration

Inspector may surface Toolsets.

---

Examples

Selected Artifact

↓

Refactor

Rename

Find References

Show Provenance

Validate

---

# Permission System

Capabilities may require permissions.

---

Examples

Delete Module

Install Plugin

Apply Migration

Run Compilation

---

Toolsets must respect security policies.

---

# Governance Integration

Governance may modify Toolset availability.

---

Examples

Forbidden Action

↓

Capability Hidden

---

Violation Detected

↓

Repair Actions Added

---

# Provenance Integration

Toolsets may expose provenance actions.

---

Examples

Show Origin

Trace Lineage

Find Generator

View Migration History

---

# Versioning Integration

Toolsets may expose version-related actions.

---

Examples

Compare Versions

Undo

Redo

Restore Snapshot

Browse Timeline

---

# Event Integration

Toolsets react to runtime events.

---

Examples

Artifact Selected

↓

Update Toolset

---

Dependency Created

↓

Enable Analysis Tools

---

Toolsets remain reactive.

---

# Plugin Support

Plugins may contribute:

Toolsets

Capabilities

Actions

Generators

Analyzers

Editors

---

Plugins operate through Toolset contracts.

---

# AI Integration

AI may contribute dynamic capabilities.

---

Examples

Generate Context

Suggest Refactoring

Analyze Domain

Explain Dependency

Find Architectural Problems

Create Workflow

---

AI capabilities remain discoverable and auditable.

---

# Workflow Toolsets

Toolsets may be composed.

---

Example

Refactoring Toolset

 ├─ Rename
 ├─ Move
 ├─ Update References
 └─ Validate

---

Complex workflows remain traceable.

---

# Toolset Registry

The platform maintains a Toolset Registry.

---

Responsibilities

Registration

Discovery

Resolution

Permission Evaluation

Lifecycle Management

---

# Design Constraints

Toolsets must be:

Dynamic

Context Aware

Permission Aware

Composable

Traceable

Extensible

Command Driven

---

# Long-Term Vision

The Toolset System becomes the capability layer of VAS.

Users do not search for tools.

Relevant capabilities emerge naturally from context.

Actions become intent driven rather than menu driven.

The platform adapts to the user's current goal.

---

# Core Principle

Contexts define focus.

Perspectives define interpretation.

Views define representation.

Toolsets define capability.

Commands execute change.

Architecture remains the source of truth.

The Toolset System connects user intent with platform behavior.