# VAS - Workspace System

Version: 1.0
Status: Draft

---

# Purpose

This document defines the Workspace System used by VAS.

The Workspace provides the user's working environment.

A Workspace is responsible for managing:

- Working Sessions
- Projects
- UI State
- Temporary State
- Editor State
- User Context

The Workspace exists independently from Projects.

Projects describe software.

Workspaces describe user activity.

---

# Philosophy

A Project represents architecture.

A Workspace represents work.

Projects may exist without a Workspace.

Workspaces may contain multiple Projects.

The Workspace is the primary user context.

---

# Core Principles

W1

Workspace is not Project.

---

W2

Workspace owns user activity.

---

W3

Workspace may contain multiple Projects.

---

W4

Workspace survives application restarts.

---

W5

Workspace manages temporary content.

---

W6

Workspace manages session recovery.

---

W7

Workspace is not a source control system.

---

# Architectural Position

Workspace
 ├─ Sessions
 ├─ Projects
 ├─ Editor State
 ├─ User Preferences
 ├─ Temporary Resources
 └─ Workspace Metadata

          ↓

Project
 ↓
Module
 ↓
Artifact
 ↓
Symbol
 ↓
Node

---

# Responsibilities

Workspace is responsible for:

- Open Projects
- Project State
- Session State
- Layout State
- User Context
- Recovery Data
- Temporary Data
- Navigation State

Workspace is not responsible for:

- Architecture
- Compilation
- Project Logic
- Governance Definitions

---

# Workspace Identity

Every Workspace contains:

WorkspaceId

Name

Metadata

Created Date

Modified Date

---

Workspace names may change.

Workspace identifiers remain stable.

---

# Workspace Types

---

## Personal Workspace

Single-user environment.

Default workspace type.

---

## Team Workspace

Shared working environment.

Future feature.

---

## Temporary Workspace

Automatically created workspace.

Supports experimentation and exploration.

---

## Recovery Workspace

Generated after abnormal shutdown.

Used to recover unsaved work.

---

# Workspace Lifecycle

States

Created

Loading

Active

Suspended

Recovering

Closing

Archived

Deleted

---

# Session System

Workspace contains Sessions.

---

Purpose

Track active work state.

---

Session Responsibilities

Open Projects

Open Editors

Navigation State

Selections

Tool State

View Configuration

---

# Session Lifecycle

Created

Restored

Active

Saved

Recovered

Closed

---

# Session Recovery

VAS must support automatic recovery.

---

Recovery Data Includes

Open Projects

Unsaved Changes

Editor State

Graph Position

Selections

Temporary Objects

---

Recovery Data must survive crashes.

---

# Project Hosting

Workspace may contain:

Zero or More Projects.

---

Examples

Workspace

 ├─ CRM Project
 ├─ ERP Project
 └─ Experimental Project

---

Projects remain independent.

Shared ownership is not implied.

---

# Temporary Projects

Workspace supports Temporary Projects.

---

Purpose

Allow architecture design before selecting storage location.

---

Examples

Untitled Project

New Architecture Draft

Imported Analysis Project

Experimental Prototype

---

Temporary Projects require no file system location.

---

# Bound Projects

Bound Projects possess physical storage.

---

Examples

D:/Projects/CRM

D:/Projects/ERP

---

Workspace references Bound Projects.

Workspace does not own their storage.

---

# Project States

Workspace tracks project states.

---

Examples

Opened

Modified

Unsaved

Validating

Compiling

Importing

Exporting

Closed

---

# Editor State

Workspace manages editor state.

---

Examples

Open Tabs

Selected Nodes

Selected Artifacts

Current Graph

Current Route

Current Layout

Scroll Positions

---

Editor State is separate from Project data.

---

# Layout System

Workspace stores UI layouts.

---

Examples

Panel Positions

Docking Layout

Window Layout

Graph Layout

Custom Views

---

Layouts are user configuration.

Not project architecture.

---

# Navigation System

Workspace stores navigation context.

---

Examples

History

Bookmarks

Pinned Artifacts

Recent Nodes

Recent Projects

---

# User Preferences

Workspace manages preferences.

---

Examples

Theme

Language

Keyboard Shortcuts

Editor Behavior

View Settings

---

Preferences are not stored inside Projects.

---

# Autosave System

Workspace provides autosave.

---

Autosave Scope

Session State

Editor State

Temporary Projects

Workspace Metadata

---

Autosave must not modify project history.

---

# Recovery System

Workspace supports crash recovery.

---

Recovery Scope

Projects

Sessions

Editors

Layouts

Temporary Data

---

Recovery must be automatic.

---

# Workspace Metadata

Workspace supports metadata.

---

Examples

Description

Tags

Favorites

Recent Activity

Custom Metadata

---

# Project Isolation

Projects remain isolated.

---

Workspace may aggregate.

Workspace may visualize.

Workspace may navigate.

Workspace may not merge project architecture.

---

# Workspace Registry

VAS maintains a Workspace Registry.

---

Responsibilities

Discovery

Recovery

Activation

Archiving

Recent Usage

---

# Multi Window Support

Future Support

Workspace
 ├─ Window A
 ├─ Window B
 └─ Window C

All referencing the same Workspace.

---

# Plugin Integration

Plugins may extend Workspace behavior.

---

Examples

Custom Views

Custom Panels

Custom Layouts

Navigation Tools

Workspace Analytics

---

Plugins may not modify project models directly.

---

# Governance Integration

Workspace participates in governance only regarding:

User Actions

Session Integrity

Plugin Permissions

Recovery Integrity

---

Architecture governance remains project responsibility.

---

# Versioning Integration

Workspace state may be versioned.

Workspace versions are separate from Project versions.

---

Project History
 ≠
 Workspace History

---

# Security

Workspace stores user-context information.

Sensitive information must remain isolated from project data.

---

Examples

Local Preferences

Authentication Tokens

Access Settings

Cached Data

---

# Storage Relationship

Workspace is persisted separately from Projects.

---

Workspace Storage

User Environment

Session Data

Editor Data

Temporary Data

---

Project Storage

Architecture

Modules

Artifacts

Nodes

Dependencies

Rules

History

---

# Design Constraints

Workspace must be:

Recoverable

Portable

Extensible

Isolated

Version Aware

Crash Resistant

Plugin Friendly

---

# Core Principle

Projects describe software.

Workspaces describe work.

Projects represent architecture.

Workspaces represent user context.

Projects are portable.

Workspaces are personal.

Architecture belongs to Projects.

Experience belongs to Workspaces.