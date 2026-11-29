# VAS - Glossary

Version: 1.0
Status: Draft

---

# Purpose

This document defines the official terminology used throughout the VAS platform.

All architectural documents, source code, plugins, modules and extensions must use these definitions consistently.

---

# Core Concepts

## Project

The highest-level container within VAS.

A Project contains all information required to describe a software system.

A Project may contain:

- Modules
- Artifacts
- Dependencies
- Rules
- Templates
- Configurations
- Graphs

The Project is the root object of the Internal Representation.

---

## Module

A logical grouping of artifacts.

Modules represent architectural domains and boundaries.

Examples:

- Authentication
- Users
- Billing
- Reporting

Modules are independent from physical file structure.

---

## Artifact

A first-class architectural element.

Artifacts are the primary building blocks of a project.

Artifacts are independent from source files.

Examples:

- Page
- Component
- Service
- Hook
- Interface
- Type
- Enum
- Store
- Function Group
- API Client

Artifacts define architecture.

Files only store implementations.

---

## File

A physical source code container.

Files are generated or imported representations of artifacts.

Files are not primary system entities.

Examples:

- UserPage.tsx
- UserService.ts
- IUser.ts
- App.vue

---

# Symbol System

## Symbol

A uniquely identifiable exported entity.

Examples:

- User
- IUser
- UserService
- createUser
- USER_ROLE

Symbols are referenced throughout the system.

Symbols may be imported or exported.

---

## Export

A symbol made available to other artifacts.

Examples:

- export interface User
- export class UserService
- export function createUser

Exports create symbols.

---

## Import

A relationship between artifacts using exported symbols.

Imports exist as graph relations.

Source code imports are generated from these relations.

---

## Reference

A connection from one symbol to another symbol.

References exist independently of source code.

---

# Structure System

## Hierarchy

A parent-child relationship between entities.

Examples:

Project
→ Module
→ Artifact

Component
→ Child Component

Layout
→ UI Element

---

## Ownership

Defines which entity is responsible for another entity.

Ownership is stronger than reference.

Deleting an owner may delete owned entities.

---

## Dependency

A directional relationship where one entity requires another.

Dependencies are validated